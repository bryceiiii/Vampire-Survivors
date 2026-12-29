# 类幸存者小游戏 · Unity 2D

[查看作品集](http://47.97.74.105/#games) · [Windows 试玩包](http://47.97.74.105/downloads/VampireSurvivors_Win64.zip)

这是基于 [VampAK1864/vampire-survivors](https://github.com/VampAK1864/vampire-survivors) 的协作改编项目，仍在开发中。玩家通过走位躲避敌群，拾取经验球，升级武器并选择强化效果。这个版本侧重手机竖屏操作和近战反馈。

## 我负责的改动

- **选角与移动**　新增[角色选择场景](Assets/Scenes/CharacterSelect.unity)，调整竖屏界面。[浮动摇杆](Assets/Scripts/UI/VirtualJoystick.cs)在手指落点出现，跟踪当前触点，松手后复位。
- **攻击与掉落**　加入[爪击武器](Assets/Scripts/Weapons/MonoBehavior/ClawWeapon.cs)，修正攻击朝向，给敌人死亡、金币和[经验球掉落](Assets/Scripts/Effects/ExpDropEffect.cs)增加动画反馈。
- **音效播放**　[角色音效播放器](Assets/Scripts/Managers/CharacterSfxPlayer.cs)轮换使用 8 个音源，按角色和动作播放对应的攻击或死亡音效。
- **测试**　为[初始武器选择](Assets/Tests/Feature1_InitialWeaponSelectTests.cs)、[移动输入](Assets/Tests/Feature2_MovementTests.cs)和[武器系统](Assets/Tests/Feature3_WeaponSystemTests.cs)补充测试。例如，验证摇杆输入优先于键盘，停止移动后仍保留最后的攻击朝向。

## 在 Unity 中运行

1. 克隆本仓库 `git clone https://github.com/bryceiiii/Vampire-Survivors.git`。
2. 用 [Unity 2022.3.62f3c1](ProjectSettings/ProjectVersion.txt) 打开项目，等待资源导入。
3. 打开 [Main Menu](Assets/Scenes/Main%20Menu.unity)，点击 Play。选角后用方向键或屏幕摇杆控制移动，升级时选择强化项。

## 项目结构

[武器配置](Assets/Scripts/Weapons/ScriptableObject/WeaponDataSO.cs)和[效果配置](Assets/Scripts/Effects/ScriptableObject/EffectSO.cs)使用 ScriptableObject。[伤害结算](Assets/Scripts/Core/DamagePipeline.cs)与[伤害飘字](Assets/Scripts/UI/DamageNumber.cs)分开处理。

## 来源与许可

原项目 [Vampire Survivors](https://github.com/VampAK1864/vampire-survivors) 由 Antonis Kyriakou、George Constantinou 和 Dimitris Achilleos 开发，原作者版权声明见 [MIT LICENSE](LICENSE)。本仓库保留了原项目历史和各协作者的提交记录。

[原版主菜单](Assets/Image/MM.png) · [原版游戏画面](Assets/Image/Game.png) · [原版开发流程图](Assets/Image/EMM.png)
