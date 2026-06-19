using UnityEngine;

/// <summary>
/// 扔纸筒 — 远程投射武器。继承 ProjectileWeapon。
/// 内置效果: Lv2 纸筒穿透 1 个敌人。
/// 外部 EffectSO: 通过 WeaponDataSO 拖拽组装。
/// </summary>
public class PaperTubeWeapon : ProjectileWeapon
{
    private int pierceCount = 0;

    protected override void SetStats()
    {
        // 使用 DamagePipeline 计算最终伤害
        damager.damageAmount = CalcDamage(stats[weaponLevel].damage);
        damager.lifeTime = stats[weaponLevel].duration;
        damager.transform.localScale = Vector3.one * stats[weaponLevel].range;
        shotCounter = 0f;
        projectile.moveSpeed = stats[weaponLevel].speed;

        // 穿透逻辑: 在 damager 碰撞时检查 pierceCount
        if (damager is EnemyDamager ed)
        {
            ed.pierceCount = pierceCount;
        }
    }

    protected override void OnLevelUpEffect(int newLevel)
    {
        if (newLevel >= 2)
        {
            pierceCount = 1;
        }
    }
}
