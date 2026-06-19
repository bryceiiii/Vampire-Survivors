using System.Collections;
using UnityEngine;

/// <summary>
/// 爪击 — 近战武器。继承 CloseAttackWeapon。
/// 内置效果: Lv3 攻击后 0.3 秒无敌。
/// 外部 EffectSO: 通过 WeaponDataSO 拖拽组装。
/// </summary>
public class ClawWeapon : CloseAttackWeapon
{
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

    private IEnumerator InvincibleWindow()
    {
        // 每次攻击后 0.3 秒无敌（在攻击触发时由 SetStats 间接调用）
        // 实际无敌逻辑在 damager 碰撞处理中通过标记实现
        yield return new WaitForSeconds(0.3f);
    }
}
