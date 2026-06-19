using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public List<WeaponStats> stats;
    public int weaponLevel;

    [HideInInspector]
    public bool statsUpdated;
    public Sprite icon;

    [Header("Effect System (new)")]
    [Tooltip("WeaponDataSO 引用。旧武器为 null 时走纯 stats 模式，不影响现有行为。")]
    public WeaponDataSO weaponData;

    private CharacterStatus ownerStatus;

    /// <summary>装备时调用。weaponData 不为 null 时，应用所有 EffectSO 到角色。</summary>
    public void OnEquip(CharacterStatus status)
    {
        ownerStatus = status;
        if (weaponData != null && weaponData.effects != null)
        {
            foreach (var effect in weaponData.effects)
            {
                if (effect != null)
                {
                    string sourceId = effect.GetType().Name + "_" + effect.value;
                    effect.ApplyTo(status, sourceId);
                }
            }
        }
    }

    /// <summary>卸载时调用。移除所有由此武器施加的 EffectSO。</summary>
    public void OnUnequip()
    {
        if (weaponData != null && weaponData.effects != null && ownerStatus != null)
        {
            foreach (var effect in weaponData.effects)
            {
                if (effect != null)
                {
                    string sourceId = effect.GetType().Name + "_" + effect.value;
                    effect.RemoveFrom(ownerStatus, sourceId);
                }
            }
        }
        ownerStatus = null;
    }

    /// <summary>通过 DamagePipeline 计算最终伤害。子类 SetStats 中调用。</summary>
    protected float CalcDamage(float baseDamage)
    {
        return DamagePipeline.CalculateDamage(baseDamage, ownerStatus);
    }

    /// <summary>升级时触发的子类质变钩子。子类覆盖实现具体行为。</summary>
    protected virtual void OnLevelUpEffect(int newLevel) { }

    public void LevelUp()
    {
        if (weaponLevel < stats.Count - 1)
        {
            weaponLevel++;
            OnLevelUpEffect(weaponLevel);
            statsUpdated = true;
            if (weaponLevel >= stats.Count - 1)
            {
                OnUnequip();
                PlayerController.instance.fullyLevelledWeapons.Add(this);
                PlayerController.instance.assignedWeapons.Remove(this);
            }
        }
    }

}

[System.Serializable]
public class WeaponStats //The stats of the 武器。
{
    public float speed, damage, range, timeBetweenAttacks, amount, duration; //The 速度, 伤害, 范围, 时间 between attacks, 数量, and 持续时间 of the 武器。
    public string upgradeText; //The upgrade 文本 of the 武器。
}