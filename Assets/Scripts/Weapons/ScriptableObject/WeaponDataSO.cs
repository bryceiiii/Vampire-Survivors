using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 武器配置数据 ScriptableObject。
/// 对标 LawHusk 的 CardDataSO — 一张武器数据 = 等级数值 + EffectSO 列表。
/// 策划在 Inspector 中拖拽 EffectSO 组装武器效果。
/// </summary>
[CreateAssetMenu(menuName = "Weapons/WeaponData", fileName = "WeaponData")]
public class WeaponDataSO : ScriptableObject
{
    [Header("基础信息")]
    public string weaponName;
    public string description;
    public Sprite icon;

    [Header("运行时")]
    [Tooltip("武器 Prefab，必须挂 Weapon 子类组件")]
    public Weapon weaponPrefab;

    [Header("效果")]
    [Tooltip("装备此武器时自动激活的被动效果")]
    public List<EffectSO> effects = new List<EffectSO>();

    [Header("升级文本")]
    [Tooltip("每级显示的升级描述，0级到满级")]
    public string[] levelUpDescriptions;
}
