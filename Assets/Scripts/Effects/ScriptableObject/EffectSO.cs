using UnityEngine;

/// <summary>
/// 效果抽象基类 (ScriptableObject)。
/// 对标 LawHusk 的 Effect 类。每个具体子类实现 ApplyTo / RemoveFrom。
/// 右键 Create > Effects > 选择子类 创建 .asset 实例。
/// </summary>
public abstract class EffectSO : ScriptableObject
{
    [Tooltip("效果数值。Multiply 模式: 1.2=+20%。Add 模式: 5=+5 点")]
    public float value = 1f;

    /// <summary>将效果应用到角色</summary>
    public abstract void ApplyTo(CharacterStatus status, string sourceId);

    /// <summary>从角色移除效果</summary>
    public abstract void RemoveFrom(CharacterStatus status, string sourceId);
}
