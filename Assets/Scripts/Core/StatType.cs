/// <summary>
/// 角色可被修改的属性类型。EffectSO 通过此枚举指定要修改哪个属性。
/// </summary>
public enum StatType
{
    DamageMultiplier,   // 所有武器伤害倍率
    MoveSpeed,          // 移动速度
    PickupRange,        // 拾取范围
    MaxHP,              // 最大生命值
}

/// <summary>
/// 状态效果的修改方式。
/// </summary>
public enum ModifyMode
{
    Multiply,   // 乘算：base × value，用于百分比加成
    Add,        // 加算：base + value，用于固定值加成
}
