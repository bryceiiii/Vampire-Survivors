using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;

public class SpinWeapon : Weapon //Inherits from the 武器 class。
{
    public float rotateSpeed; //The 速度 at which the 武器 rotates。
    public Transform holder, fireballToSpawn; //The holder of the 武器 and the fireball to 生成。
    public float timeBetweenSpawn; //The 时间 between spawning fireballs。
    private float spawnCounter; //The 计数器 for the 生成时间。
    public EnemyDamager damager; //The 敌人 damager。

    void Start()
    {
        SetStats(); //设置stats。
        UIController.instance.levelUpButtons[0].UpdateButtonDisplay(this); //更新 the 按钮显示。
        
    }

    void Update()
    {
       //holder.rotation = Quaternion.Euler(0f, 0f, holder.rotation.eulerAngles.z + (rotateSpeed * 时间.deltaTime)); // Rotate the 武器 around the z-axis。
       holder.rotation = Quaternion.Euler(0f, 0f, holder.rotation.eulerAngles.z + (rotateSpeed * Time.deltaTime * stats[weaponLevel].speed)); //Rotate the 武器 around the z-axis。
        spawnCounter -= Time.deltaTime; //减少生成计数器。
        if(spawnCounter <= 0) //如果生成计数器 is less than or equal to 0。
        {
            spawnCounter = timeBetweenSpawn; //重置 the 生成计数器。

            //Instantiate(fireballToSpawn, fireballToSpawn.位置, fireballToSpawn.rotation, holder).gameObject.SetActive(true); // 生成火球 at the fireball's 位置 and rotation as a child of the holder。

            for (int i = 0; i < stats[weaponLevel].amount; i++) //对于每个fireball。
            {
                float rot = (360f / stats[weaponLevel].amount) * i; //Calculate the rotation。
                Instantiate(fireballToSpawn, fireballToSpawn.position, Quaternion.Euler(0f, 0f, rot), holder).gameObject
                    .SetActive(true); //Instantiate the fireball at the 位置 and rotation。
                SFXManager.instance.PlaySFX(8); //播放音效。
            }
        }
        if(statsUpdated) //如果stats are updated。
        {
            SetStats(); //设置stats。
            statsUpdated = false; //设置属性已更新 to false。
        }
    }
    public void SetStats() //设置 the stats of the 武器。
    {
        damager.damageAmount = stats[weaponLevel].damage; //设置伤害量 of the damager to the 伤害 of the 武器。
        transform.localScale= Vector3.one * stats[weaponLevel].range; //设置scale of the 武器 to the 范围 of the 武器。
        timeBetweenSpawn = stats[weaponLevel].timeBetweenAttacks; //设置时间 between 生成 to the 时间 between attacks of the 武器。
        damager.lifeTime = stats[weaponLevel].duration; //设置生命周期 of the damager to the 持续时间 of the 武器。
        spawnCounter=0f; //重置 the 生成计数器。
    }
}