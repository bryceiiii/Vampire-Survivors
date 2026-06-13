using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public List<WeaponStats> stats; //The stats of the 武器。
    public int weaponLevel; //The 等级 of the 武器。
    
    [HideInInspector]
    public bool statsUpdated; //如果stats are updated。
    public Sprite   icon; //The icon of the 武器。
    public void LevelUp() //等级 up the 武器。
    {
        if(weaponLevel < stats.Count - 1) //如果武器 等级 is less than the stats 数量。
        {
            weaponLevel++; //增加武器 等级。
            statsUpdated= true; //设置属性已更新 to true。
            if (weaponLevel >= stats.Count -1 ) //如果武器 等级 is greater than or equal to the stats 数量。
            {
                PlayerController.instance.fullyLevelledWeapons.Add(this); //将武器 to the 完全升级武器。
                PlayerController.instance.assignedWeapons.Remove(this); //Remove the 武器 from the 已分配武器。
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