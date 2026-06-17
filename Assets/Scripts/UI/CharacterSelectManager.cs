using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 角色选择界面管理器
/// 实现左右滑动选择角色、锁定/解锁状态显示、开始游戏和商店入口
/// </summary>
public class CharacterSelectManager : MonoBehaviour
{
    public static CharacterSelectManager instance;

    [Header("场景设置")]
    public string gameSceneName = "Main";          // 游戏场景名称

    [Header("角色卡片容器")]
    public RectTransform cardsContainer;            // 卡片父容器
    public GameObject characterCardPrefab;          // 角色卡片预制体
    public float cardSpacing = 250f;                // 卡片间距
    public float swipeSpeed = 10f;                  // 滑动速度

    [Header("指示器")]
    public Transform dotsContainer;                 // 指示点父容器
    public GameObject dotPrefab;                    // 指示点预制体 (激活=金色, 未激活=灰色)

    [Header("UI文本")]
    public Text coinText;                           // 顶部金币显示
    public Text characterNameText;                  // 角色名称
    public Text characterHPText;                    // 角色HP
    public Text characterATKText;                   // 角色攻击力
    public Text hintText;                           // 提示文字

    [Header("按钮")]
    public Button startButton;                      // 开始游戏按钮
    public Button shopButton;                       // 商店按钮
    public Button leftArrowButton;                  // 左箭头
    public Button rightArrowButton;                 // 右箭头

    [Header("商店面板")]
    public GameObject shopPanel;                    // 商店面板
    public Transform shopGridContainer;             // 商店网格容器
    public GameObject shopItemPrefab;               // 商店项预制体
    public Text shopCoinText;                      // 商店金币显示

    [Header("锁定卡片样式")]
    public Color lockedOverlayColor = new Color(0, 0, 0, 0.75f); // 黑色遮罩
    public Color unlockedNameColor = Color.white;
    public Color lockedNameColor = new Color(0.5f, 0.5f, 0.5f);
    public Sprite lockIcon;                         // 锁定图标

    // 内部状态
    private List<CharacterData> characters;
    private List<GameObject> cardObjects = new List<GameObject>();
    private List<Image> dotImages = new List<Image>();
    private int currentIndex = 0;
    private float targetScrollX;
    private bool isDragging = false;
    private Vector2 dragStartPos;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // 从 GameDataManager 获取数据（加空保护）
        if (GameDataManager.instance == null)
        {
            Debug.LogWarning("[CharacterSelectManager] GameDataManager 未找到，尝试查找...");
            GameDataManager.instance = FindObjectOfType<GameDataManager>();
        }
        
        if (GameDataManager.instance != null)
        {
            characters = GameDataManager.instance.allCharacters;
            currentIndex = GameDataManager.instance.selectedCharacterIndex;
        }
        else
        {
            Debug.LogError("[CharacterSelectManager] GameDataManager 不可用，角色选择功能将受限。");
            characters = new List<CharacterData>();
            currentIndex = 0;
        }

        // 初始化界面
        SetupCards();
        SetupDots();
        UpdateCoinDisplay();
        UpdateCharacterInfo();
        SetupButtons();

        // 初始位置
        targetScrollX = -currentIndex * cardSpacing;
        UpdateCardPositions(true);

        // 初始隐藏商店
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    #region 卡片设置

    private void SetupCards()
    {
        for (int i = 0; i < characters.Count; i++)
        {
            GameObject cardObj = Instantiate(characterCardPrefab, cardsContainer);
            cardObjects.Add(cardObj);

            var card = cardObj.GetComponent<CharacterCardUI>();
            if (card != null)
            {
                bool isUnlocked = GameDataManager.instance.IsCharacterUnlocked(i);
                card.Setup(characters[i], isUnlocked);
            }

            // 设置初始位置
            RectTransform rt = cardObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = new Vector2(i * cardSpacing, 0);
            }
        }
    }

    private void UpdateCardPositions(bool instant = false)
    {
        float currentX = cardsContainer.anchoredPosition.x;
        float newX = instant ? targetScrollX : Mathf.Lerp(currentX, targetScrollX, Time.deltaTime * swipeSpeed);
        cardsContainer.anchoredPosition = new Vector2(newX, cardsContainer.anchoredPosition.y);

        // 更新卡片缩放和透明度
        for (int i = 0; i < cardObjects.Count; i++)
        {
            RectTransform rt = cardObjects[i].GetComponent<RectTransform>();
            float cardWorldX = rt.anchoredPosition.x + newX;
            float distanceFromCenter = Mathf.Abs(cardWorldX);
            float normalizedDist = Mathf.Clamp01(distanceFromCenter / cardSpacing);

            float scale = Mathf.Lerp(1.1f, 0.85f, normalizedDist);
            float alpha = Mathf.Lerp(1f, 0.5f, normalizedDist);

            rt.localScale = Vector3.Lerp(rt.localScale, Vector3.one * scale, Time.deltaTime * 10f);

            var card = cardObjects[i].GetComponent<CharacterCardUI>();
            if (card != null)
            {
                card.SetAlpha(Mathf.Lerp(card.GetAlpha(), alpha, Time.deltaTime * 10f));
            }
        }
    }

    #endregion

    #region 指示器

    private void SetupDots()
    {
        for (int i = 0; i < characters.Count; i++)
        {
            GameObject dot = Instantiate(dotPrefab, dotsContainer);
            Image img = dot.GetComponent<Image>();
            dotImages.Add(img);
            if (img != null)
            {
                img.color = (i == currentIndex) ? Color.yellow : new Color(1, 1, 1, 0.3f);
            }
        }
    }

    private void UpdateDots()
    {
        for (int i = 0; i < dotImages.Count; i++)
        {
            if (dotImages[i] != null)
            {
                dotImages[i].color = (i == currentIndex) ? Color.yellow : new Color(1, 1, 1, 0.3f);
            }
        }
    }

    #endregion

    #region 控制逻辑

    public void SelectCharacter(int index)
    {
        if (index < 0 || index >= characters.Count) return;

        currentIndex = index;
        GameDataManager.instance.selectedCharacterIndex = index;
        GameDataManager.instance.SaveGameData();

        targetScrollX = -index * cardSpacing;
        UpdateDots();
        UpdateCharacterInfo();
    }

    public void PreviousCharacter()
    {
        if (currentIndex > 0)
            SelectCharacter(currentIndex - 1);
    }

    public void NextCharacter()
    {
        if (currentIndex < characters.Count - 1)
            SelectCharacter(currentIndex + 1);
    }

    public void StartGame()
    {
        // 检查当前角色是否解锁
        if (!GameDataManager.instance.IsCharacterUnlocked(currentIndex))
        {
            // 提示未解锁
            Debug.LogWarning("该角色未解锁！");
            return;
        }

        // 将选中的角色数据传递给新场景
        GameDataManager.instance.selectedCharacterIndex = currentIndex;
        GameDataManager.instance.SaveGameData();

        // 加载游戏场景
        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleShop()
    {
        if (shopPanel != null)
        {
            bool isOpen = !shopPanel.activeSelf;
            Debug.Log($"[ToggleShop] 商店{(isOpen ? "打开" : "关闭")}, shopPanel.activeSelf={shopPanel.activeSelf}");
            shopPanel.SetActive(isOpen);
        }
        else
        {
            Debug.LogError("[ToggleShop] shopPanel 为空！请在 Inspector 中拖入 ShopPanel。");
        }
    }

    /// <summary>
    /// 公开的刷新商店方法（ShopPanelHelper OnEnable 时自动调用）
    /// </summary>
    public void RefreshShop()
    {
        if (shopPanel == null || !shopPanel.activeSelf) return;
        SetupShop();
    }

    #endregion

    #region UI更新

    public void UpdateCoinDisplay()
    {
        string coinStr = GameDataManager.instance.totalCoins.ToString();
        if (coinText != null)
            coinText.text = coinStr;
        if (shopCoinText != null)
            shopCoinText.text = coinStr;
    }

    private void UpdateCharacterInfo()
    {
        if (currentIndex >= 0 && currentIndex < characters.Count)
        {
            var ch = characters[currentIndex];
            bool unlocked = GameDataManager.instance.IsCharacterUnlocked(currentIndex);

            if (characterNameText != null)
            {
                characterNameText.text = ch.characterName;
                characterNameText.color = unlocked ? unlockedNameColor : lockedNameColor;
            }
            if (characterHPText != null)
                characterHPText.text = "❤ " + ch.baseHP.ToString();
            if (characterATKText != null)
                characterATKText.text = "⚔ " + ch.baseAttack.ToString();

            // 更新开始按钮
            if (startButton != null)
            {
                var btnText = startButton.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.text = unlocked ? "开始游戏" : "🔒 未解锁";
                }
                startButton.interactable = unlocked;
            }
        }
    }

    void SetupButtons()
    {
        if (leftArrowButton != null)
            leftArrowButton.onClick.AddListener(PreviousCharacter);
        if (rightArrowButton != null)
            rightArrowButton.onClick.AddListener(NextCharacter);
        if (startButton != null)
            startButton.onClick.AddListener(StartGame);
        if (shopButton != null)
        {
            shopButton.onClick.AddListener(ToggleShop);
            Debug.Log("[SetupButtons] 商店按钮事件已绑定");
        }
        else
        {
            Debug.LogError("[SetupButtons] shopButton 为空！商店按钮无法工作。");
        }
    }

    #endregion

    #region 商店

    private void SetupShop()
    {
        if (shopGridContainer == null)
        {
            Debug.LogError("[SetupShop] shopGridContainer 为空！");
            return;
        }
        if (shopItemPrefab == null)
        {
            Debug.LogError("[SetupShop] shopItemPrefab 为空！");
            return;
        }

        UpdateCoinDisplay();

        // 清除旧项
        foreach (Transform child in shopGridContainer)
        {
            Destroy(child.gameObject);
        }

        Debug.Log($"[SetupShop] 创建商店物品, characters.Count={characters.Count}");

        // 创建商店项
        for (int i = 0; i < characters.Count; i++)
        {
            int index = i;
            GameObject itemObj = Instantiate(shopItemPrefab, shopGridContainer);
            var itemUI = itemObj.GetComponent<ShopItemUI>();
            if (itemUI != null)
            {
                bool owned = GameDataManager.instance.IsCharacterUnlocked(index);
                itemUI.Setup(characters[index], owned, () => PurchaseCharacter(index));
            }
            else
            {
                Debug.LogError($"[SetupShop] 预制体上未找到 ShopItemUI 组件！");
            }
        }
    }

    public void PurchaseCharacter(int index)
    {
        if (GameDataManager.instance.PurchaseCharacter(index))
        {
            UpdateCoinDisplay();
            UpdateCharacterInfo();
            SetupShop(); // 刷新商店
            UpdateCardsUnlockState(); // 刷新卡片锁定状态
        }
        else
        {
            Debug.LogWarning("金币不足！");
        }
    }

    private void UpdateCardsUnlockState()
    {
        for (int i = 0; i < cardObjects.Count && i < characters.Count; i++)
        {
            var card = cardObjects[i].GetComponent<CharacterCardUI>();
            if (card != null)
            {
                bool unlocked = GameDataManager.instance.IsCharacterUnlocked(i);
                card.Setup(characters[i], unlocked);
            }
        }
    }

    #endregion

    #region 输入处理（支持滑动和键盘）

    private void Update()
    {
        // 键盘输入
        if (!isDragging)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                PreviousCharacter();
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                NextCharacter();
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                StartGame();
        }

        // 卡片位置动画
        UpdateCardPositions();
    }

    // 滑动开始
    public void OnDragStart()
    {
        isDragging = true;
        dragStartPos = cardsContainer.anchoredPosition;
    }

    // 滑动中
    public void OnDrag(Vector2 delta)
    {
        cardsContainer.anchoredPosition = new Vector2(
            cardsContainer.anchoredPosition.x + delta.x,
            cardsContainer.anchoredPosition.y
        );
    }

    // 滑动结束
    public void OnDragEnd()
    {
        isDragging = false;
        float currentX = cardsContainer.anchoredPosition.x;
        int nearestIndex = Mathf.RoundToInt(-currentX / cardSpacing);
        nearestIndex = Mathf.Clamp(nearestIndex, 0, characters.Count - 1);
        SelectCharacter(nearestIndex);
    }

    #endregion
}
