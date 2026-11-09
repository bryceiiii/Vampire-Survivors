using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// BDD 行为测试基类 — 提供单例 mock、测试对象创建与清理。
/// 对应 BDD 规格：.workbuddy/artifacts/bdd-features-v1.md
/// </summary>
public abstract class BddTestBase
{
    [TearDown]
    public void TearDown()
    {
        // 恢复时间缩放，避免影响后续测试
        Time.timeScale = 1f;

        // 清空所有被测单例引用
        PlayerController.instance = null;
        UIController.instance = null;
        VirtualJoystick.instance = null;
        SFXManager.instance = null;
        PlayerStatController.instance = null;
        PlayerHealthController.instance = null;
        ExperienceLevelController.instance = null;
        CoinController.instance = null;
        DamageNumberController.instance = null;

        // 清理测试期间创建的对象（按名称前缀识别）
        GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].name.StartsWith("Test", StringComparison.Ordinal))
            {
                UnityEngine.Object.DestroyImmediate(all[i]);
            }
        }
    }

    // ---------- 创建 mock 对象 ----------

    protected static PlayerController CreatePlayerController()
    {
        var go = new GameObject("TestPlayer");
        var player = go.AddComponent<PlayerController>();
        // 空 Animator：避免 Update 中 anim.SetBool 空引用
        player.anim = go.AddComponent<Animator>();
        player.unassignedWeapons = new List<Weapon>();
        player.assignedWeapons = new List<Weapon>();
        player.fullyLevelledWeapons = new List<Weapon>();
        return player;
    }

    protected static UIController CreateUIController()
    {
        var go = new GameObject("TestUI");
        var ui = go.AddComponent<UIController>();
        ui.levelUpPanel = new GameObject("TestLevelUpPanel");
        ui.levelUpPanel.SetActive(false);
        ui.levelUpButtons = new LevelUpSellectionButton[0];
        return ui;
    }

    protected static VirtualJoystick CreateJoystick()
    {
        var go = new GameObject("TestJoystick");
        go.AddComponent<RectTransform>(); // Awake 需要 RectTransform

        // 先创建底座和手柄子对象，再挂 VirtualJoystick（AddComponent 会立即触发 Awake 查找子对象）
        var baseGO = new GameObject("JoystickBase");
        baseGO.transform.SetParent(go.transform, false);
        var baseRect = baseGO.AddComponent<RectTransform>();
        baseRect.sizeDelta = new Vector2(200f, 200f);

        var handleGO = new GameObject("JoystickHandle");
        handleGO.transform.SetParent(baseGO.transform, false);
        var handleRect = handleGO.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(100f, 100f);

        var joystick = go.AddComponent<VirtualJoystick>();
        return joystick;
    }

    /// <summary>创建一个带两级 stats 的武器，初始 level 0。</summary>
    protected static Weapon CreateWeapon(string name)
    {
        var go = new GameObject(name);
        var weapon = go.AddComponent<Weapon>();
        weapon.stats = new List<WeaponStats>
        {
            new WeaponStats { damage = 8f, timeBetweenAttacks = 1f, amount = 1, duration = 0.5f, range = 1f, speed = 0f, upgradeText = "Lv1" },
            new WeaponStats { damage = 10f, timeBetweenAttacks = 0.9f, amount = 1, duration = 0.5f, range = 1f, speed = 0f, upgradeText = "Lv2" }
        };
        weapon.weaponLevel = 0;
        return weapon;
    }

    // ---------- 反射辅助 ----------

    /// <summary>通过反射调用 private Update 方法。</summary>
    protected static void InvokeUpdate(MonoBehaviour behaviour)
    {
        MethodInfo method = behaviour.GetType().GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(method, behaviour.GetType().Name + " 没有 Update 方法");
        method.Invoke(behaviour, null);
    }

    /// <summary>通过反射把摇杆置为激活状态并注入方向（IsActive 与 _direction 均为私有）。</summary>
    protected static void SetJoystickActive(VirtualJoystick joystick, Vector2 direction)
    {
        FieldInfo activeField = typeof(VirtualJoystick).GetField("<IsActive>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(activeField, "找不到 IsActive 的 backing field");
        activeField.SetValue(joystick, true);

        FieldInfo dirField = typeof(VirtualJoystick).GetField("_direction", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.IsNotNull(dirField, "找不到 _direction 字段");
        dirField.SetValue(joystick, direction);
    }
}
