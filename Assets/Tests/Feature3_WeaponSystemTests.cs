using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Feature 3: 武器系统（BDD 规格 bdd-features-v1.md）
/// 核心诉求：武器升级、满级后从升级池移除、属性更新标志。
/// 注：自动攻击的即时生成逻辑（damager/投射物）依赖完整场景与 SFXManager，
///     留待更重的集成测试，此处聚焦可单测的升级生命周期。
/// </summary>
public class Feature3_WeaponSystemTests : BddTestBase
{
    /// <summary>创建一个指定等级数量的武器（初始 level 0）。</summary>
    private static Weapon CreateWeaponWithLevels(string name, int levelCount)
    {
        var go = new GameObject(name);
        var weapon = go.AddComponent<Weapon>();
        weapon.stats = new List<WeaponStats>();
        for (int i = 0; i < levelCount; i++)
        {
            weapon.stats.Add(new WeaponStats
            {
                damage = 8f + i,
                timeBetweenAttacks = 1f,
                amount = 1,
                duration = 0.5f,
                range = 1f,
                speed = 0f,
                upgradeText = "Lv" + i
            });
        }
        weapon.weaponLevel = 0;
        return weapon;
    }

    // Scenario: 武器升级后属性正确更新（statsUpdated 置位，等级 +1）
    [Test]
    public void LevelUp_NotMaxLevel_IncrementsLevelAndFlagsUpdate()
    {
        // Given: 3 级武器（max index = 2），当前 level 0
        var player = CreatePlayerController();
        var weapon = CreateWeaponWithLevels("TestWeapon", 3);
        player.assignedWeapons = new List<Weapon> { weapon };
        player.fullyLevelledWeapons = new List<Weapon>();

        // When: 升级一次（0 -> 1，未满级）
        weapon.LevelUp();

        // Then: 等级 +1，statsUpdated 置位，武器仍在已分配列表
        Assert.AreEqual(1, weapon.weaponLevel, "等级应为 1");
        Assert.IsTrue(weapon.statsUpdated, "statsUpdated 应置位");
        Assert.AreEqual(1, player.assignedWeapons.Count, "未满级不应移除");
        Assert.AreEqual(0, player.fullyLevelledWeapons.Count);
    }

    // Scenario: 武器达到满级后从升级池中移除
    [Test]
    public void LevelUp_MaxLevel_MovesToFullyLevelled()
    {
        // Given: 2 级武器（max index = 1），当前 level 0
        var player = CreatePlayerController();
        var weapon = CreateWeaponWithLevels("TestWeapon", 2);
        player.assignedWeapons = new List<Weapon> { weapon };
        player.fullyLevelledWeapons = new List<Weapon>();

        // When: 升级到满级（0 -> 1）
        weapon.LevelUp();

        // Then: 武器进入 fullyLevelledWeapons，从 assignedWeapons 移除
        Assert.AreEqual(1, weapon.weaponLevel);
        Assert.AreEqual(1, player.fullyLevelledWeapons.Count, "满级武器应进入满级列表");
        Assert.AreEqual(0, player.assignedWeapons.Count, "满级武器应从已分配列表移除");
    }

    // Scenario: 已满级武器再次升级不应产生变化（边界）
    [Test]
    public void LevelUp_AlreadyMaxLevel_DoesNothing()
    {
        // Given: 2 级武器，当前已满级 level 1
        var player = CreatePlayerController();
        var weapon = CreateWeaponWithLevels("TestWeapon", 2);
        weapon.weaponLevel = 1;
        player.assignedWeapons = new List<Weapon>();
        player.fullyLevelledWeapons = new List<Weapon> { weapon };

        // When: 对已满级武器调用 LevelUp
        weapon.LevelUp();

        // Then: 等级不变，仍留在满级列表
        Assert.AreEqual(1, weapon.weaponLevel, "满级后等级不应再变");
        Assert.AreEqual(1, player.fullyLevelledWeapons.Count);
        Assert.AreEqual(0, player.assignedWeapons.Count);
    }
}
