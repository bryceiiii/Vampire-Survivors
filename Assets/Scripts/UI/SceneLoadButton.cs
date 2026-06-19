using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 场景加载按钮适配器
/// 挂到任意Button上，在Inspector中设置目标场景名即可
/// 可选择性检查角色是否解锁（配合CharacterSelectManager使用）
/// </summary>
[RequireComponent(typeof(Button))]
public class SceneLoadButton : MonoBehaviour
{
    [Header("目标场景")]
    [Tooltip("要加载的场景名称（必须先在Build Settings中加入）")]
    public string targetSceneName = "Main";

    [Header("角色解锁检查（可选）")]
    [Tooltip("是否需要检查当前选中的角色已解锁")]
    public bool requireUnlockedCharacter = true;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    /// <summary>
    /// 手动触发绑定（编辑器工具调用），运行时自动绑
    /// </summary>
    public void ManualBind()
    {
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }

        // 如果有角色锁要求，初始化时更新按钮状态
        if (requireUnlockedCharacter)
        {
            UpdateButtonState();
        }
    }

    private void OnEnable()
    {
        if (requireUnlockedCharacter)
            UpdateButtonState();
    }

    private void Start()
    {
        ManualBind();
    }

    private void UpdateButtonState()
    {
        if (button == null) return;

        bool isUnlocked = true;
        if (GameDataManager.instance != null)
        {
            int idx = GameDataManager.instance.selectedCharacterIndex;
            isUnlocked = GameDataManager.instance.IsCharacterUnlocked(idx);
        }

        button.interactable = isUnlocked;

        // 更新按钮文字
        var label = button.GetComponentInChildren<Text>();
        if (label != null)
        {
            label.text = isUnlocked ? "开始游戏" : "🔒 未解锁";
        }
    }

    public void OnClick()
    {
        if (requireUnlockedCharacter && GameDataManager.instance != null)
        {
            int idx = GameDataManager.instance.selectedCharacterIndex;
            if (!GameDataManager.instance.IsCharacterUnlocked(idx))
            {
                Debug.LogWarning($"[SceneLoadButton] 角色未解锁，无法开始游戏。");
                return;
            }
        }

        if (!string.IsNullOrEmpty(targetSceneName))
        {
            Debug.Log($"[SceneLoadButton] 加载场景: {targetSceneName}");
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            Debug.LogError("[SceneLoadButton] 目标场景名为空！请在Inspector中设置。");
        }
    }
}
