using UnityEngine;

/// <summary>
/// 静态伤害计算管道。所有武器在 SetStats() 中调用此方法获得最终伤害值。
/// 流程: 基础伤害 → 查询角色 Status 加成 → 返回最终伤害。
/// </summary>
public static class DamagePipeline
{
    /// <summary>
    /// 计算最终伤害。
    /// </summary>
    /// <param name="baseDamage">武器 stats 表中的原始伤害</param>
    /// <param name="character">攻击者的 CharacterStatus</param>
    /// <returns>经过所有加成后的最终伤害</returns>
    public static float CalculateDamage(float baseDamage, CharacterStatus character)
    {
        if (character == null) return baseDamage;

        float final = baseDamage;
        final *= character.GetStatMultiplier(StatType.DamageMultiplier);
        return Mathf.Max(final, 1f);
    }
}
