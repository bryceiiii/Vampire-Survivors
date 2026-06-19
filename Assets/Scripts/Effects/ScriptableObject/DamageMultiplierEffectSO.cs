using UnityEngine;

/// <summary>
/// 伤害倍率效果。装备武器时，往角色 statusList 写入一条 DamageMultiplier。
/// </summary>
[CreateAssetMenu(menuName = "Effects/DamageMultiplier", fileName = "DamageMultiplier")]
public class DamageMultiplierEffectSO : EffectSO
{
    public override void ApplyTo(CharacterStatus status, string sourceId)
    {
        var effect = new StatusEffect(
            sourceId: sourceId,
            statKey: StatType.DamageMultiplier,
            value: value,
            mode: ModifyMode.Multiply
        );
        status.ApplyStatusEffect(effect);
    }

    public override void RemoveFrom(CharacterStatus status, string sourceId)
    {
        status.RemoveEffectsBySource(sourceId);
    }
}
