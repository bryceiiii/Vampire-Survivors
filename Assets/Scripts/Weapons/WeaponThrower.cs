using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponThrower : Weapon
{
    public EnemyDamager damager; //The 敌人 damager。
    private float throwCounter; //The 计数器 for the throw。
    
    //Start 在第一帧更新前调用。
    void Start()
    {
        
    }

    //Update 每帧调用一次。
    void Update()
    {
        if(statsUpdated == true) //如果stats are updated。
        {
            statsUpdated = false; //设置属性已更新 to false。
            SetStats(); //设置stats。
        }
        throwCounter -= Time.deltaTime; //减少throw 计数器。
        if (throwCounter <= 0)
        {
            throwCounter = stats[weaponLevel].timeBetweenAttacks; //重置 the throw 计数器。
            for (int i = 0; i < stats[weaponLevel].amount; i++)
            {
                Instantiate(damager, damager.transform.position, damager.transform.rotation).gameObject.SetActive(true); //Instantiate the damager at the 位置 and rotation。

            }

            SFXManager.instance.PlaySFXPitched(4); //播放音效。
        }
    }
    void SetStats() //设置 the stats of the 武器。
    {
        damager.damageAmount = stats[weaponLevel].damage; //设置伤害量 of the damager to the 伤害 of the 武器。
        damager.lifeTime = stats[weaponLevel].duration; //设置生命周期 of the damager to the 持续时间 of the 武器。
        damager.transform.localScale = Vector3.one * stats[weaponLevel].range; //设置scale of the damager to the 范围 of the 武器。
        throwCounter = 0f; //重置 the throw 计数器。
    }
}
