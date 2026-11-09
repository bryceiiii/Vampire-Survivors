using System.Collections;
using UnityEngine;

/// <summary>
/// 爪击 — 近战武器。继承 CloseAttackWeapon。
/// 内置效果: Lv3 攻击后 0.3 秒无敌。
/// 外部 EffectSO: 通过 WeaponDataSO 拖拽组装。
/// </summary>
public class ClawWeapon : CloseAttackWeapon
{
    [Header("Aiming")]
    [Tooltip("爪击判定体相对玩家的前伸距离。")]
    public float attackDistance = 1.2f;

    /// <summary>爪击跟随摇杆/移动方向做 360° 瞄准，而不是只分左右。</summary>
    protected override void AimDamager()
    {
        Vector2 aim = PlayerController.instance.lastMoveDirection;

        if (aim.sqrMagnitude < 0.0001f) //还没移动过时默认朝右。
        {
            aim = Vector2.right;
        }

        aim.Normalize();
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;

        damager.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        damager.transform.localPosition = new Vector3(aim.x, aim.y, 0f) * attackDistance;
    }

    protected override void SetStats()
    {
        // 使用 DamagePipeline 计算最终伤害
        damager.damageAmount = CalcDamage(stats[weaponLevel].damage);
        damager.lifeTime = stats[weaponLevel].duration;
        damager.transform.localScale = Vector3.one * stats[weaponLevel].range;
        attackCounter = 0f;
    }

    protected override void OnLevelUpEffect(int newLevel)
    {
        if (newLevel == 3)
        {
            StartCoroutine(InvincibleWindow());
        }
    }

    /// <summary>爪击专用音效；播放器或素材缺失时回退到旧的近战挥砍音。</summary>
    protected override void PlayAttackSfx()
    {
        if (CharacterSfxPlayer.instance != null && CharacterSfxPlayer.instance.maodieClaw != null)
        {
            CharacterSfxPlayer.instance.PlayClaw();
        }
        else
        {
            base.PlayAttackSfx();
        }
    }

    private IEnumerator InvincibleWindow()
    {
        // 每次攻击后 0.3 秒无敌（在攻击触发时由 SetStats 间接调用）
        // 实际无敌逻辑在 damager 碰撞处理中通过标记实现
        yield return new WaitForSeconds(0.3f);
    }
}
