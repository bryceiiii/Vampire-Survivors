using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamager : MonoBehaviour
{
    public float damageAmount; //The 数量 of 伤害 the 敌人 deals。
    public float lifeTime, growSpeed = 5f; //The lifetime of the 敌人 and the 速度 at which the 敌人 grows。
    private Vector3 targetSize; //The 目标大小 of the 敌人。
    public bool shouldKnockBack; //Should the 敌人 knock back the 玩家。
    public bool destroyParent; //Should the 父对象 be 销毁。
    public bool damageOverTime; //Should the 伤害 be dealt over 时间。
    public float timeBetweenDamage; //The 时间 between 伤害。
    private float damageCounter; //The 计数器 for the 伤害。
    private List<EnemyController> enemiesInRange = new List<EnemyController>(); //enemies in 范围。
    public bool destroyOnImpact; //Should the 敌人 be 销毁 on impact。
    public int pierceCount; //穿透计数，>0 时不立即销毁，碰撞后递减
    void Start()
    {
        //销毁(gameObject, lifeTime); // 销毁 the 敌人 after the lifetime。

        targetSize = transform.localScale; //设置目标大小 to the 当前 scale。
        transform.localScale = Vector3.zero; //设置scale to zero。
    }

    void Update()
    {
        transform.localScale = Vector3.MoveTowards(transform.localScale, targetSize, growSpeed * Time.deltaTime); //Grow the 敌人 towards the 目标大小。

        lifeTime -= Time.deltaTime; //减少lifetime。

        if(lifeTime <= 0) //如果lifetime is less than or equal to 0。
        {
            targetSize = Vector3.zero; //设置目标大小 to zero。

            if(transform.localScale.x == 0f) //如果scale is zero。
            {
                Destroy(gameObject); //销毁the 敌人。

                if(destroyParent) //如果父对象 should be 销毁。
                {
                    Destroy(transform.parent.gameObject); //销毁the 父对象。
                }
            }
        }

        if (damageOverTime == true) //如果伤害 is over 时间。
        {
            damageCounter -= Time.deltaTime; //减少伤害计数器。
            if(damageCounter <= 0) //如果伤害计数器 is less than or equal to 0。
            {
                damageCounter = timeBetweenDamage; //重置 the 伤害计数器。
                for(int i = 0; i < enemiesInRange.Count; i++) //对于每个敌人 in 范围。
                {
                    if (enemiesInRange[i] != null) //如果敌人 is not null。
                    {
                        enemiesInRange[i].TakeDamage(damageAmount, shouldKnockBack); //Take 伤害。
                    }
                    else //如果敌人 is null。
                    {
                        enemiesInRange.RemoveAt(i); //Remove the 敌人 from the 列表。
                        i--; //减少计数器。
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) //当the 敌人 碰撞 with something。
    {
        if(damageOverTime == false) //如果伤害 is not over 时间。
        {
            if(collision.tag == "Enemy") //如果敌人 碰撞 with the 玩家。
            {
                collision.GetComponent<EnemyController>().TakeDamage(damageAmount, shouldKnockBack); //Take 伤害。
                if(destroyOnImpact) //如果敌人 should be 销毁 on impact。
                {
                    if (pierceCount > 0)
                    {
                        pierceCount--;
                    }
                    else
                    {
                        Destroy(gameObject); //销毁the 敌人。
                    }
                }
            }
        }
        else //如果伤害 is over 时间。
        {
            if(collision.tag == "Enemy") //如果敌人 碰撞 with the 玩家。
            {
                enemiesInRange.Add(collision.GetComponent<EnemyController>()); //将敌人 to the 列表。
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision) //当the 敌人 exits a 碰撞。
    {
        if(damageOverTime) //如果伤害 is over 时间。
        {
            if(collision.tag == "Enemy") //如果敌人 exits a 碰撞。
            {
                enemiesInRange.Remove(collision.GetComponent<EnemyController>()); //Remove the 敌人 from the 列表。
            }
        }
    }
}