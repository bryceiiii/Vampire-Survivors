using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Feature 1: 初始武器选择（BDD 规格 bdd-features-v1.md）
/// 核心诉求：游戏开始时弹出武器选择面板，玩家选择而非随机获得武器。
/// </summary>
public class Feature1_InitialWeaponSelectTests : BddTestBase
{
    // Scenario: 游戏开始时弹出武器选择面板 → 游戏暂停 + 面板激活
    [Test]
    public void ShowInitialWeaponSelect_PausesGameAndShowsPanel()
    {
        // Given: 玩家未装备武器，UI 控制器就绪
        var player = CreatePlayerController();
        var ui = CreateUIController();
        player.unassignedWeapons = new List<Weapon>();

        // When: 游戏开始触发初始武器选择
        ui.ShowInitialWeaponSelect();

        // Then: 游戏暂停，升级面板激活
        Assert.AreEqual(0f, Time.timeScale, "应暂停游戏（Time.timeScale = 0）");
        Assert.IsTrue(ui.levelUpPanel.activeSelf, "应激活武器选择面板");
    }

    // Scenario: 选择面板没有武器时不崩溃
    [Test]
    public void ShowInitialWeaponSelect_EmptyWeapons_DoesNotThrow()
    {
        // Given: unassignedWeapons 列表为空
        var player = CreatePlayerController();
        var ui = CreateUIController();
        player.unassignedWeapons = new List<Weapon>();

        // When/Then: 调用不应抛出异常，仍暂停游戏
        Assert.DoesNotThrow(() => ui.ShowInitialWeaponSelect());
        Assert.AreEqual(0f, Time.timeScale);
        Assert.IsTrue(ui.levelUpPanel.activeSelf);
    }

    // Scenario: 玩家点击选择一把武器 → 该武器被装备并激活
    [Test]
    public void AddWeapon_EquipsAndActivatesWeapon()
    {
        // Given: 一把未分配的武器
        var player = CreatePlayerController();
        var weapon = CreateWeapon("TestWeapon");
        weapon.gameObject.SetActive(false);
        player.unassignedWeapons = new List<Weapon> { weapon };

        // When: 玩家选择该武器（AddWeapon(Weapon) 重载）
        player.AddWeapon(weapon);

        // Then: 武器进入已分配列表，从未分配列表移除，且被激活
        Assert.AreEqual(1, player.assignedWeapons.Count, "应装备 1 把武器");
        Assert.AreEqual(0, player.unassignedWeapons.Count, "未分配列表应为空");
        Assert.IsTrue(weapon.gameObject.activeSelf, "武器应被激活");
    }
}
