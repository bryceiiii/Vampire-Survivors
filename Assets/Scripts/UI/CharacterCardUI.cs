using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 角色卡片UI组件 - 挂在角色卡片预制体上
/// 所有文本使用 UnityEngine.UI.Text（由Editor一键生成脚本创建）
/// </summary>
public class CharacterCardUI : MonoBehaviour
{
    [Header("卡片组件")]
    public Image characterImage;            // 角色图片
    public Image characterImageMask;        // 锁定变黑遮罩 (黑色半透明 Image)
    public GameObject lockOverlay;          // 锁定覆盖层 (含锁图标+价格)
    public Text lockPriceText;              // 解锁价格文本
    public Text characterNameText;          // 角色名
    public Text hpText;                     // HP文本
    public Text atkText;                    // 攻击力文本

    [Header("视觉样式")]
    public CanvasGroup canvasGroup;         // 控制整体透明度 (可选)
    public Color nameColorUnlocked = Color.white;
    public Color nameColorLocked = new Color(0.4f, 0.4f, 0.4f);

    private float currentAlpha = 1f;

    /// <summary>
    /// 设置卡片数据
    /// </summary>
    public void Setup(CharacterData data, bool isUnlocked)
    {
        // 角色图片
        if (characterImage != null)
        {
            if (data.characterSprite != null)
            {
                characterImage.sprite = data.characterSprite;
                characterImage.color = isUnlocked ? Color.white : new Color(0.3f, 0.3f, 0.3f, 1f);
            }
            else
            {
                // 没有sprite时用角色名首字做占位符
                characterImage.sprite = null;
                // 用角色名hash生成一个颜色作为占位
                int hash = data.characterName.GetHashCode();
                float hue = Mathf.Abs(hash % 360) / 360f;
                Color placeholderColor = isUnlocked 
                    ? Color.HSVToRGB(hue, 0.6f, 0.8f) 
                    : new Color(0.2f, 0.2f, 0.2f, 1f);
                characterImage.color = placeholderColor;
            }
        }

        // 黑色遮罩（锁定角色图片上覆盖一层黑色）
        if (characterImageMask != null)
        {
            characterImageMask.gameObject.SetActive(!isUnlocked);
        }

        // 锁定覆盖层
        if (lockOverlay != null)
        {
            lockOverlay.SetActive(!isUnlocked);
        }

        // 价格文本
        if (lockPriceText != null)
        {
            lockPriceText.text = isUnlocked ? "" : "🪙 " + data.unlockPrice.ToString();
        }

        // 角色名
        if (characterNameText != null)
        {
            characterNameText.text = data.characterName;
            characterNameText.color = isUnlocked ? nameColorUnlocked : nameColorLocked;
        }

        // 属性
        if (hpText != null)
            hpText.text = "❤ " + data.baseHP.ToString();
        if (atkText != null)
            atkText.text = "⚔ " + data.baseAttack.ToString();
    }

    /// <summary>
    /// 设置透明度（用于滑动缩放动画）
    /// </summary>
    public void SetAlpha(float alpha)
    {
        currentAlpha = alpha;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha;
        }
    }

    /// <summary>
    /// 获取当前透明度
    /// </summary>
    public float GetAlpha()
    {
        if (canvasGroup != null) 
            return canvasGroup.alpha;
        return currentAlpha;
    }
}
