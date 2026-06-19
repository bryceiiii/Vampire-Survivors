/// <summary>
/// 一条运行时状态效果。EffectSO.ApplyTo 写入，EffectSO.RemoveFrom 移除。
/// CharacterStatus 遍历此列表聚合所有修改。
/// </summary>
[System.Serializable]
public class StatusEffect
{
    /// <summary>来源标识，格式: "{EffectSO类名}_{StatType}"，用于卸载时精确移除</summary>
    public string sourceId;

    /// <summary>要修改哪个属性</summary>
    public StatType statKey;

    /// <summary>修改数值：Multiply 模式下 1.2 = +20%，Add 模式下 5 = +5 点</summary>
    public float value;

    /// <summary>修改方式：乘算或加算</summary>
    public ModifyMode mode;

    public StatusEffect(string sourceId, StatType statKey, float value, ModifyMode mode)
    {
        this.sourceId = sourceId;
        this.statKey = statKey;
        this.value = value;
        this.mode = mode;
    }
}
