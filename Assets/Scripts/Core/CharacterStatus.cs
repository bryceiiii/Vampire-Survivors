using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 角色的运行时状态管理器。挂在 PlayerController 或 Enemy 上。
/// 管理所有激活的 StatusEffect，提供属性聚合查询和伤害接口。
/// </summary>
public class CharacterStatus : MonoBehaviour
{
    [Header("HP")]
    public IntVariable hp;

    [Header("Stat Multipliers (aggregated from statusList)")]
    public float damageMultiplier = 1f;
    public float moveSpeedBonus = 0f;
    public float pickupRangeBonus = 0f;
    public float maxHPBonus = 0f;

    /// <summary>所有激活的状态效果</summary>
    private List<StatusEffect> statusList = new List<StatusEffect>();

    void Awake()
    {
        if (hp == null)
        {
            hp = new IntVariable(100);
        }
    }

    void Start()
    {
        RecalculateStats();
    }

    // ==================== Effect 管理 ====================

    /// <summary>添加一个状态效果，并重算属性</summary>
    public void ApplyStatusEffect(StatusEffect effect)
    {
        statusList.Add(effect);
        RecalculateStats();
    }

    /// <summary>按来源ID移除所有匹配的状态效果</summary>
    public void RemoveEffectsBySource(string sourceId)
    {
        statusList.RemoveAll(e => e.sourceId == sourceId);
        RecalculateStats();
    }

    // ==================== 属性聚合 ====================

    /// <summary>遍历 statusList，重新计算所有聚合属性</summary>
    public void RecalculateStats()
    {
        // 重置为基准值
        damageMultiplier = 1f;
        moveSpeedBonus = 0f;
        pickupRangeBonus = 0f;
        maxHPBonus = 0f;

        foreach (var effect in statusList)
        {
            switch (effect.statKey)
            {
                case StatType.DamageMultiplier:
                    if (effect.mode == ModifyMode.Multiply)
                        damageMultiplier *= effect.value;
                    else
                        damageMultiplier += effect.value;
                    break;

                case StatType.MoveSpeed:
                    if (effect.mode == ModifyMode.Multiply)
                        moveSpeedBonus += (effect.value - 1f);
                    else
                        moveSpeedBonus += effect.value;
                    break;

                case StatType.PickupRange:
                    if (effect.mode == ModifyMode.Multiply)
                        pickupRangeBonus += (effect.value - 1f);
                    else
                        pickupRangeBonus += effect.value;
                    break;

                case StatType.MaxHP:
                    if (effect.mode == ModifyMode.Multiply)
                        maxHPBonus += (effect.value - 1f);
                    else
                        maxHPBonus += effect.value;
                    break;
            }
        }
    }

    /// <summary>获取指定属性的总倍率。DamagePipeline 调用此方法。</summary>
    public float GetStatMultiplier(StatType statType)
    {
        switch (statType)
        {
            case StatType.DamageMultiplier:
                return damageMultiplier;
            case StatType.MoveSpeed:
                return 1f + moveSpeedBonus;
            case StatType.PickupRange:
                return 1f + pickupRangeBonus;
            case StatType.MaxHP:
                return 1f + maxHPBonus;
            default:
                return 1f;
        }
    }

    // ==================== HP ====================

    public void TakeDamage(int amount)
    {
        hp.TakeDamage(amount);
    }

    public void Heal(int amount)
    {
        hp.Heal(amount);
    }
}
