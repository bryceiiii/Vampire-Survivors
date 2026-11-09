using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Rigidbody2D theRB; //The rigidbody component。
    public float moveSpeed; //The 速度 at which the 敌人 moves。
    private Transform target; //The 目标 that the 敌人 will follow。
    public float damage; //The 伤害 that the 敌人 deals。
    public float hitWaitTime = 1f; //The 时间 to wait before the 敌人 can hit the 玩家 again。
    private float hitCounter; //The 计数器 for the 击中等待时间。
    public float health = 5f; //The 生命值 of the 敌人。
    public float knockBackTime = .5f; //The 时间 to knock back the 敌人。
    private float knockBackCounter; //The 计数器 for the 击退时间。
    public int expToGive = 1; //The 经验 to give when the 敌人 is 销毁。
    public int coinValue = 1; //The value of the 金币。
    public float coinDropRate = 0.5f; //The 速率 at which the 金币 drops。

    [Header("Death State")]
    public string dieTriggerName = "Die"; //Animator 中死亡状态的 Trigger 名称。
    public float deathAnimationTime = 1f; //播放死亡动画的时长，结束后再掉落奖励并销毁。
    private bool isDead; //防止死亡逻辑被重复触发。
    private Animator deathAnimator; //敌人身上的 Animator（挂在 Sprite 子物体）。
    private EnemyAnimation enemyAnimation; //原有的呼吸缩放动画，死亡时要停掉。

    void Start()
    {
        //目标 = FindObjectOfType<PlayerController>().transform; // Find the 玩家 and 设置 it as the 目标。
        target = PlayerHealthController.instance.transform; //Find the 玩家 and 设置 it as the 目标。

        //死亡状态机：Animator 挂在 Sprite 子物体上，这里自动查找。
        deathAnimator = GetComponentInChildren<Animator>();
        enemyAnimation = GetComponentInChildren<EnemyAnimation>();
    }

    void Update()
    {
        if (isDead) //死亡动画播放期间不再追踪玩家。
        {
            if (theRB != null)
            {
                theRB.velocity = Vector2.zero;
            }

            return;
        }

        if (PlayerController.instance.gameObject.activeSelf == true) //如果玩家 is not 激活。
        {
            if (knockBackCounter > 0) //如果knock back 计数器 is greater than 0。
            {
                knockBackCounter -= Time.deltaTime; //减少knock back 计数器。

                if (moveSpeed > 0) //如果移动速度 is greater than 0。
                {
                    moveSpeed = -moveSpeed * 2f; //设置移动速度 to the negative 移动速度 times 2。
                }

                if (knockBackCounter <= 0) //如果knock back 计数器 is less than or equal to 0。
                {
                    moveSpeed = Mathf.Abs(moveSpeed *
                                          .5f); //设置移动速度 to the negative 移动速度 times 0.5。
                }
            }

            theRB.velocity =
                (target.position - transform.position).normalized * moveSpeed; //Move the 敌人 towards the 目标。

            if (hitCounter > 0) //如果hit 计数器 is greater than 0。
            {
                hitCounter -= Time.deltaTime; //减少hit 计数器。
            }
        }
        else
        {
            theRB.velocity = Vector2.zero; //设置velocity to 0。
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) //当the 敌人 碰撞 with something。
    {
        if (collision.gameObject.tag == "Player" && hitCounter <= 0f) //如果敌人 碰撞 with the 玩家。
        {
            PlayerHealthController.instance.TakeDamage(damage); //Take 10 伤害。

            hitCounter = hitWaitTime; //设置hit 计数器 to the 击中等待时间。
        }
    }

    public void TakeDamage(float damageToTake) //Take 伤害。
    {
        if (isDead) //已经进入死亡状态，忽略后续伤害。
        {
            return;
        }

        health -= damageToTake; //减少生命值 by the 伤害。

        if (health <= 0) //如果生命值 is less than or equal to 0。
        {
            Die(); //播放死亡状态机。
            EnemySfxProfile sfxProfile = GetComponent<EnemySfxProfile>();
            if (sfxProfile == null || !sfxProfile.HasDeathSfx) //有专属死亡音时交给 EnemySfxProfile 播，避免双响。
            {
                SFXManager.instance.PlaySFXPitched(0); //播放音效。
            }
        }
        else
        {
            SFXManager.instance.PlaySFXPitched(1); //播放音效。
        }

        DamageNumberController.instance.SpawnDamage(damageToTake, transform.position); //生成the 伤害数字。
    }

    /// <summary>进入死亡状态：停止移动/碰撞，播放 EnemyDie 动画，动画结束后掉经验与金币并销毁。</summary>
    private void Die()
    {
        isDead = true;

        if (deathAnimator == null) //同帧出生就被击杀时 Start 可能还没跑，这里补一次查找。
        {
            deathAnimator = GetComponentInChildren<Animator>();
        }

        if (theRB != null)
        {
            theRB.velocity = Vector2.zero;
        }

        //停止与玩家的碰撞，避免尸体继续造成伤害。
        Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }

        if (enemyAnimation != null) //停掉呼吸缩放，避免和死亡动画打架。
        {
            enemyAnimation.enabled = false;
        }

        if (deathAnimator != null && deathAnimator.runtimeAnimatorController != null)
        {
            deathAnimator.SetTrigger(dieTriggerName); //AnyState -> EnemyDie。
            Invoke(nameof(DropRewardsAndDestroy), deathAnimationTime); //等动画播完再掉落。
        }
        else
        {
            DropRewardsAndDestroy(); //没有状态机时保持旧行为，立刻掉落。
        }
    }

    private void DropRewardsAndDestroy()
    {
        ExperienceLevelController.instance.SpawnExp(transform.position,
            expToGive); //设置经验 when the 敌人 is 销毁。
        if (Random.value <= coinDropRate) //如果随机值 is less than or equal to the 金币 drop 速率。
        {
            CoinController.instance.DropCoin(transform.position, coinValue); //Drop the 金币。
        }

        Destroy(gameObject); //销毁the 敌人。
    }

    public void TakeDamage(float damageToTake, bool shouldKnockBack) //Take 伤害。
    {
        TakeDamage(damageToTake); //Take 伤害。

        if (shouldKnockBack == true) //如果敌人 should be knocked back。
        {
            knockBackCounter = knockBackTime; //设置knock back 计数器 to the 击退时间。
        }
    }
}