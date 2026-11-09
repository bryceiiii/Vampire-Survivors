using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class CloseAttackWeapon : Weapon
{
    public EnemyDamager damager; //The 敌人 damager。
    protected float attackCounter, direction;
    
    //Start 在第一帧更新前调用。
    void Start()
    {
        SetStats();//设置stats。
    }

    //Update 每帧调用一次。
    protected virtual void Update()
    {
        if (statsUpdated == true) //如果stats are updated。
        {
            statsUpdated = false; //设置属性已更新 to false。
            SetStats(); //设置stats。
        }
        attackCounter -= Time.deltaTime; //减少attack 计数器。
        if (attackCounter <= 0) //如果attack 计数器 is less than or equal to 0。
        {
            attackCounter = stats[weaponLevel].timeBetweenAttacks; //重置 the attack 计数器。
            AimDamager(); //调整伤害判定体的朝向（子类可覆盖为全方向瞄准）。
            Instantiate(damager, damager.transform.position, damager.transform.rotation,transform).gameObject.SetActive(true); //Instantiate the damager at the 位置 and rotation。
            for (int i=1; i< stats[weaponLevel].amount; i++) //对于每个attack。
            {
                float rot = (360f / stats[weaponLevel].amount) * i; //Calculate the rotation。
                Instantiate(damager, damager.transform.position, Quaternion.Euler(0f,0f,damager.transform.rotation.eulerAngles.z+rot), transform).gameObject.SetActive(true); //Instantiate the damager at the 位置 and rotation。
            }
            PlayAttackSfx(); //播放攻击音效（子类可覆盖）。

        }
    }
    /// <summary>攻击音效钩子。默认保持旧行为（剑挥砍），供子类覆盖为专属音效。</summary>
    protected virtual void PlayAttackSfx()
    {
        SFXManager.instance.PlaySFXPitched(9); //播放音效。
    }

    /// <summary>调整伤害判定体的朝向。默认保持旧行为（只看水平方向），供子类覆盖。</summary>
    protected virtual void AimDamager()
    {
        direction = PlayerController.instance.lastMoveDirection.x; //从玩家控制器读取最后移动方向。
        if(direction != 0) //如果horizontal axis is not 0。
        {
            if (direction > 0) //如果horizontal axis is greater than 0。
            {
                damager.transform.rotation = Quaternion.identity; //设置rotation of the damager。
            }
            else //如果horizontal axis is less than 0。
            {
                damager.transform.rotation = Quaternion.Euler(0f, 0f, 180f); //设置rotation of the damager。
            }
        }
    }

    protected virtual void SetStats() //设置 the stats of the 武器。
    {
        damager.damageAmount = stats[weaponLevel].damage; //设置伤害量 of the damager to the 伤害 of the 武器。
        damager.lifeTime = stats[weaponLevel].duration; //设置生命周期 of the damager to the 持续时间 of the 武器。
        damager.transform.localScale = Vector3.one * stats[weaponLevel].range; //设置scale of the damager to the 范围 of the 武器。
        attackCounter = 0f; //重置 the attack 计数器。
        
    }
}
