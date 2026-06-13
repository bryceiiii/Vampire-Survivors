using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ZoneWeapon : Weapon
{
    public EnemyDamager damager; //The 敌人 damager。
    private float spawnTime, spawnCounter; //The 时间 between spawning and the 计数器 for the 生成时间。
    //Start 在第一帧更新前调用。
    void Start()
    {
        SetStats();
    }

    //Update 每帧调用一次。
    void Update()
    {
        if (statsUpdated == true) //如果stats are updated。
        {
            statsUpdated = false; //设置属性已更新 to false。
            SetStats(); //设置stats。
        }
        spawnCounter -= Time.deltaTime; //减少生成计数器。
        if (spawnCounter <= 0) //如果生成计数器 is less than or equal to 0。
        {
            spawnCounter = spawnTime; //重置 the 生成计数器。
            Instantiate(damager, damager.transform.position, Quaternion.identity, transform).gameObject.SetActive(true); //Instantiate the damager at the 位置。
            SFXManager.instance.PlaySFXPitched(10); //播放音效。

        }
    }

    void SetStats() //设置 the stats of the 武器。
    {
        damager.damageAmount = stats[weaponLevel].damage; //设置伤害量 of the damager to the 伤害 of the 武器。
        damager.lifeTime = stats[weaponLevel].duration; //设置生命周期 of the damager to the 持续时间 of the 武器。
        damager.timeBetweenDamage = stats[weaponLevel].speed; //设置时间 between 伤害 to the 速度 of the 武器。
        damager.transform.localScale = Vector3.one * stats[weaponLevel].range; //设置scale of the damager to the 范围 of the 武器. GK\。
        spawnTime = stats[weaponLevel].timeBetweenAttacks; //设置生成时间 to the 时间 between attacks of the 武器。
        spawnCounter = 0f; //重置 the 生成计数器。
    }
}
