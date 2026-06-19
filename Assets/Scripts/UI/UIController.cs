using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public static UIController instance; //创建 UIController 的单例实例。

    public void Awake()
    {
        instance = this; //将实例设置为当前对象。
    }

    public Slider explvlSlider; //The 经验等级滑动条。
    public TMP_Text explvlText; //The 经验等级文本。

    public LevelUpSellectionButton[] levelUpButtons; //The 升级按钮。

    public GameObject levelUpPanel; //The 升级面板。
    public TMP_Text coinText; //The 金币文本。
    public GameObject levelEndScreen; //The 关卡结束面板。
    public TMP_Text endTimeText; //The 结束时间文本。

    public PlayerStatUpgradeDisplay moveSpeedUpgradeDisplay,
        healthUpgradeDisplay,
        pickupRangeUpgradeDisplay,
        maxWeaponsUpgradeDisplay; //The 玩家属性升级显示。

    public TMP_Text timeText; //The 时间文本。
    public string mainMenuName; //The 主菜单场景。

    public GameObject pauseScreen; //The 暂停界面。

    //Start 在第一帧更新前调用。
    void Start()
    {
    }

    //Update 每帧调用一次。
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) //如果escape key is pressed。
        {
            PauseUnpause(); //暂停 and unpause the 游戏。
        }
    }

    public void UpdateExperience(int currentExp, int levelExp, int currentLvl) //更新 the 经验。
    {
        explvlSlider.maxValue = levelExp; //设置最大 value of the 滑动条 to the 升级经验。
        explvlSlider.value = currentExp; //设置value of the 滑动条 to the 当前经验。
        explvlText.text = "等级：" + currentLvl; //设置文本 to the 当前等级 and 经验。
    }

    public void SkipLevelUp() //Skip the 等级。
    {
        levelUpPanel.SetActive(false); //设置升级面板 to false。
        Time.timeScale = 1f; //设置timescale to 1。
    }

    public void ShowInitialWeaponSelect() //显示初始武器选择面板。
    {
        levelUpPanel.SetActive(true); //激活升级面板。
        Time.timeScale = 0f; //暂停游戏。

        List<WeaponDataSO> availableWeapons = new List<WeaponDataSO>();
        availableWeapons.AddRange(PlayerController.instance.weaponPool); //从武器卡池获取。
        availableWeapons.RemoveAll(w => w == null); //过滤空引用

        for (int i = 0; i < levelUpButtons.Length; i++) //遍历所有升级按钮。
        {
            if (i < availableWeapons.Count) //如果还有可用武器。
            {
                levelUpButtons[i].UpdateButtonDisplay(availableWeapons[i]); //显示武器。
                levelUpButtons[i].gameObject.SetActive(true); //激活按钮。
            }
            else //如果没有更多武器。
            {
                levelUpButtons[i].gameObject.SetActive(false); //隐藏按钮。
            }
        }
    }

    public void UpdateCoins() //更新 the 金币。
    {
        coinText.text = "金币：" + CoinController.instance.currentCoins; //设置金币文本 to the 当前 金币。
    }

    public void PurchaseMoveSpeed() //购买the 移动速度。
    {
        PlayerStatController.instance.PurchaseMoveSpeed();
        SkipLevelUp();
    }

    public void PurchaseHealth() //购买the 生命值。
    {
        PlayerStatController.instance.PurchaseHealth();
        SkipLevelUp();
    }

    public void PurchasePickupRange() //购买the 拾取范围。
    {
        PlayerStatController.instance.PurchasePickupRange();
        SkipLevelUp();
    }

    public void PurchaseMaxWeapons() //购买the 最大武器数。
    {
        PlayerStatController.instance.PurchaseMaxWeapons();
        SkipLevelUp();
    }

    public void UpdateTimer(float time) //更新 the timer。
    {
        float minutes = Mathf.FloorToInt(time / 60); //设置minutes to the 时间 divided by 60。
        float seconds = Mathf.FloorToInt(time % 60); //设置seconds to the 时间 modulo 60。
        timeText.text =
            "时间：" + minutes + ":" + seconds.ToString("00"); //设置时间文本 to the minutes and seconds。
    }

    public void GoToMainMenu() //Go to the 主菜单。
    {
        SceneManager.LoadScene(mainMenuName); //Load the 主菜单。
        Time.timeScale = 1f; //设置时间缩放 to 1。
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f; //设置时间缩放 to 1。
    }

    public void QuitGame() //退出 the 游戏。
    {
        Application.Quit(); //退出 the 应用程序。
    }

    public void PauseUnpause() //暂停 and unpause the 游戏。
    {
        if (pauseScreen.activeSelf == false) //如果暂停界面 is 激活。
        {
            pauseScreen.SetActive(true); //设置暂停界面 to the opposite of itself。
            Time.timeScale = 0f; //设置时间缩放 to 0。
        }
        else
        {
            pauseScreen.SetActive(false); //设置暂停界面 to the opposite of itself。
            if (levelUpPanel.activeSelf == false) //如果升级面板 is not 激活。
            {
                Time.timeScale = 1f; //设置时间缩放 to 1。

            }
        }
    }
}