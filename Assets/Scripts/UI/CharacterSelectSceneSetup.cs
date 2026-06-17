using UnityEngine;

/// <summary>
/// 角色选择场景初始化器
/// 放在 Main 游戏场景中，在 Start 时根据选择的角色设置玩家属性
/// </summary>
public class CharacterSelectSceneSetup : MonoBehaviour
{
    [Header("角色属性覆盖")]
    public bool applyCharacterStats = true;     // 是否应用角色属性

    private void Start()
    {
        if (!applyCharacterStats) return;

        // 确保 GameDataManager 存在
        if (GameDataManager.instance == null)
        {
            Debug.LogWarning("GameDataManager 未找到，使用默认属性。");
            return;
        }

        CharacterData selectedChar = GameDataManager.instance.GetSelectedCharacter();
        if (selectedChar == null)
        {
            Debug.LogWarning("未选择角色，使用默认属性。");
            return;
        }

        Debug.Log($"应用角色属性: {selectedChar.characterName}");

        // 应用角色属性到玩家
        var stats = PlayerStatController.instance;
        var health = PlayerHealthController.instance;
        var player = PlayerController.instance;

        if (stats == null || health == null || player == null)
        {
            Debug.LogWarning("玩家组件未找到，无法应用角色属性。");
            return;
        }

        selectedChar.ApplyToPlayer(stats, health, player);
    }
}
