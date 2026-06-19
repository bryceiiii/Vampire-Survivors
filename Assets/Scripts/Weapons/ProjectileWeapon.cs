using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileWeapon : Weapon
{
    public EnemyDamager damager; //The 敌人 damager。

    public Projectile projectile; //The projectile。
    protected float shotCounter; //The 计数器 for the shot。
    public float weaponRange; //The 范围 of the 武器。
    public LayerMask whatIsEnemy; //The layer mask for the 敌人。
    //Start 在第一帧更新前调用。
    void Start()
    {
        SetStats(); //设置stats。
    }

    //Update 每帧调用一次。
    void Update()
    {
        if (statsUpdated == true) //如果stats are updated。
        {
            statsUpdated = false; //设置属性已更新 to false。
            SetStats(); //设置stats。
        }
        shotCounter -= Time.deltaTime; //减少shot 计数器。
        if (shotCounter <= 0) //如果shot 计数器 is less than or equal to 0。
        {
            shotCounter = stats[weaponLevel].timeBetweenAttacks; //重置 the shot 计数器。
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, weaponRange * stats[weaponLevel].range, whatIsEnemy); //Get all the enemies in the 范围。
            if(enemies.Length > 0) //如果there are enemies in the 范围。
            {
                for (int i = 0; i < stats[weaponLevel].amount; i++) //对于每个敌人 in the 范围。
                {
                   Vector3 targetPosition = enemies[Random.Range(0, enemies.Length)].transform.position; //Get the 目标 位置。
                   Vector3 direction = targetPosition - transform.position; //Get the direction。
                   float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; //Get the angle。
                   angle -= 90; //Subtract 90 from the angle。
                   projectile.transform.rotation = Quaternion.AngleAxis(angle,Vector3.forward); //设置rotation of the projectile。
                   Instantiate(projectile, projectile.transform.position, projectile.transform.rotation).gameObject.SetActive(true); //Instantiate the projectile at the 位置 and rotation。
                }
                SFXManager.instance.PlaySFXPitched(6); //播放音效。
            }
         }
    }
    protected virtual void SetStats() //设置 the stats of the 武器。
    {
        damager.damageAmount = stats[weaponLevel].damage; //设置伤害量 of the damager to the 伤害 of the 武器。
        damager.lifeTime = stats[weaponLevel].duration; //设置生命周期 of the damager to the 持续时间 of the 武器。
        damager.transform.localScale = Vector3.one * stats[weaponLevel].range; //设置scale of the damager to the 范围 of the 武器。
        shotCounter = 0f; //重置 the shot 计数器。
        projectile.moveSpeed = stats[weaponLevel].speed; //设置移动速度 of the projectile to the 速度 of the 武器。
    }
}
