using UnityEngine;

/// <summary>
/// 角色数据 ScriptableObject - 定义每个可选角色的属性
/// 在Unity中: Assets → Create → Character Data
/// </summary>
[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("基本信息")]
    public string characterName = "新角色";      // 角色名称
    public Sprite characterSprite;               // 角色图片 (用于UI卡片)
    public RuntimeAnimatorController animatorController; // 角色动画控制器 (用于游戏中)

    [Header("角色属性")]
    public int baseHP = 100;                     // 基础生命值
    public int baseAttack = 10;                  // 基础攻击力
    public float baseMoveSpeed = 5f;             // 基础移动速度
    public float basePickupRange = 1.5f;         // 基础拾取范围
    public int baseMaxWeapons = 3;               // 基础最大武器数

    [Header("解锁条件")]
    public int unlockPrice = 500;                // 解锁所需金币
    public bool isDefaultUnlocked = false;       // 是否默认拥有

    /// <summary>
    /// 将此角色属性应用到玩家
    /// </summary>
    public void ApplyToPlayer(PlayerStatController stats, PlayerHealthController health, PlayerController player)
    {
        // 设置生命值
        if (health != null)
        {
            health.maxHealth = baseHP;
            health.currentHealth = baseHP;
            health.healthSlider.maxValue = baseHP;
            health.healthSlider.value = baseHP;
        }

        // 设置移动速度
        if (player != null)
        {
            player.moveSpeed = baseMoveSpeed;
            player.pickupRange = basePickupRange;
            player.maxWeapons = baseMaxWeapons;
        }
    }
}
