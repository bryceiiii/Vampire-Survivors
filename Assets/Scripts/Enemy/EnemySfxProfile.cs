using UnityEngine;

/// <summary>
/// 敌人音效档案：挂在敌人 prefab 根节点，声明自己是哪种角色。
/// 攻击音效在撞到玩家时播放，死亡音效在 EnemyController.health 归零的那一帧播放。
/// 不改 EnemyController，避免影响现有 6 个 prefab 的共用逻辑。
/// </summary>
[RequireComponent(typeof(EnemyController))]
public class EnemySfxProfile : MonoBehaviour
{
    public EnemySfxKind kind = EnemySfxKind.None;
    [Min(0f)] public float attackCooldown = 1f;

    private EnemyController controller;
    private float nextAttackTime;
    private bool deathPlayed;

    /// <summary>调试/验收用：实际成功触发过几次攻击音效。</summary>
    public int AttackCount { get; private set; }

    /// <summary>该敌人是否有专属死亡音；没有时 EnemyController 继续用旧的通用死亡音兜底。</summary>
    public bool HasDeathSfx
    {
        get
        {
            return kind != EnemySfxKind.None &&
                   CharacterSfxPlayer.instance != null &&
                   CharacterSfxPlayer.instance.GetEnemyDeathClip(kind) != null;
        }
    }

    void Awake()
    {
        controller = GetComponent<EnemyController>();
    }

    void Update()
    {
        if (deathPlayed || controller == null) return;

        // health 归零的那一帧就播，不等死亡动画结束。
        if (controller.health <= 0f)
        {
            deathPlayed = true;
            if (CharacterSfxPlayer.instance != null)
            {
                CharacterSfxPlayer.instance.PlayEnemyDeath(kind);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (kind == EnemySfxKind.None) return;
        if (!collision.gameObject.CompareTag("Player")) return;
        if (Time.time < nextAttackTime) return;

        float cooldown = controller != null ? controller.hitWaitTime : attackCooldown;
        nextAttackTime = Time.time + Mathf.Max(0.1f, cooldown);

        if (CharacterSfxPlayer.instance != null)
        {
            CharacterSfxPlayer.instance.PlayEnemyAttack(kind);
            AttackCount++;
        }
    }
}
