/// <summary>
/// 带边界检查的整数变量。用于 HP 等需要限制范围的值。
/// 值变化时通过回调通知 UI 更新。
/// </summary>
[System.Serializable]
public class IntVariable
{
    public int currentValue;
    public int maxValue;

    public System.Action<int, int> OnValueChanged; // (current, max)

    public IntVariable(int max)
    {
        maxValue = max;
        currentValue = max;
    }

    public void SetValue(int value)
    {
        currentValue = value;
        if (currentValue < 0) currentValue = 0;
        if (currentValue > maxValue) currentValue = maxValue;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }

    public void TakeDamage(int amount)
    {
        currentValue -= amount;
        if (currentValue < 0) currentValue = 0;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }

    public void Heal(int amount)
    {
        currentValue += amount;
        if (currentValue > maxValue) currentValue = maxValue;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }

    public bool IsDead => currentValue <= 0;
    public float Ratio => maxValue > 0 ? (float)currentValue / maxValue : 0f;
}
