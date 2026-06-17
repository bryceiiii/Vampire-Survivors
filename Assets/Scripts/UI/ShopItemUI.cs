using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 商店商品UI组件 - 挂在商店物品预制体上
/// 所有文本使用 UnityEngine.UI.Text（由Editor一键生成脚本创建）
/// </summary>
public class ShopItemUI : MonoBehaviour
{
    [Header("UI组件")]
    public Image characterImage;            // 角色图片
    public Text nameText;                   // 角色名
    public Text priceText;                  // 价格文本
    public Button purchaseButton;           // 购买按钮
    public GameObject ownedBadge;           // "已拥有"标记
    public GameObject priceGroup;           // 价格组 (可选)

    private System.Action onPurchase;

    /// <summary>
    /// 设置商店物品数据
    /// </summary>
    public void Setup(CharacterData data, bool owned, System.Action purchaseCallback)
    {
        onPurchase = purchaseCallback;

        // 角色图片
        if (characterImage != null)
        {
            if (data.characterSprite != null)
                characterImage.sprite = data.characterSprite;
            characterImage.color = owned ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
        }

        // 名字
        if (nameText != null)
            nameText.text = data.characterName;

        // 已拥有/未拥有状态
        if (ownedBadge != null)
            ownedBadge.SetActive(owned);
        if (priceGroup != null)
            priceGroup.SetActive(!owned);

        // 价格
        if (priceText != null)
        {
            priceText.text = owned ? "✔ 已拥有" : ("🪙 " + data.unlockPrice.ToString());
            priceText.color = owned ? Color.green : new Color(1f, 0.84f, 0f);
        }

        // 购买按钮
        if (purchaseButton != null)
        {
            purchaseButton.onClick.RemoveAllListeners();
            var btnLabel = purchaseButton.GetComponentInChildren<Text>();
            
            if (owned)
            {
                if (btnLabel != null) btnLabel.text = "✔ 已拥有";
                purchaseButton.interactable = false;
            }
            else
            {
                if (btnLabel != null) btnLabel.text = "购买";
                purchaseButton.interactable = true;
                purchaseButton.onClick.AddListener(() => onPurchase?.Invoke());
            }
        }
    }
}
