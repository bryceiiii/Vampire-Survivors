# AGENTS.md

> 本文件是给在本仓库工作的 AI Agent（以及人类协作者）的**操作规程**。
> 读完这一份就能安全开工。设计细节不要在这里找，去 `gdd-v1.md`。

---

## 1. 项目速览

| 项 | 值 |
|---|---|
| 名称 | 耄耋幸存者 · 博古架之战（仓库名 Vampire-Survivors） |
| 引擎 | Unity **2022.3.62f3c1**（版本必须一致，见 `ProjectSettings/ProjectVersion.txt`） |
| 类型 | 2D 竖屏 Roguelike / Vampire Survivors-like |
| 平台 | Android / iOS，单手操作（虚拟摇杆 + 单按钮） |
| 主题 | 中文互联网「耄耋宇宙」：暴躁橘猫 vs 狗族 |
| 语言 | C#，无第三方架构框架，纯 Unity 原生 |
| 测试 | **目前没有任何测试代码**（Test Framework 已装，`Assets` 下无 Tests 目录） |
| 当前状态 | 骨架可玩，核心机制「哈气」未实现 |

---

## 2. 五条铁律

违反其中任何一条，宁可停下来问，也不要"先做了再说"。

### 铁律 1｜设计以 `gdd-v1.md` 为唯一真相源
- 路径：`.workbuddy/artifacts/gdd-v1.md`
- 所有玩法规则、数值、系统边界以此为准。`gdd-demo-v0.5.md` 是早期裁剪版，只用于参考实现优先级，不作为设计依据。
- **标注 `[P]` 的数值是假设，不是结论。** 不要把 `[P]` 值当既定平衡去"优化"，也不要未经 playtest 就改动它们并声称"修正了平衡"。

### 铁律 2｜只加不重构
- 新功能优先**新建脚本 + 挂载**，不改老类的公开结构。
- 历史上一次"初步重构"（commit `e7500df`）引入了 `CharacterStatus`，结果是**两套 HP 系统并存至今**（见 §6.2）。重构的代价在这个项目里被反复验证过。

### 铁律 3｜`Main.unity` 是手工调过的资产，禁不起合并
- 该场景的 CanvasScaler（1080×1920 / MatchHeight / PPU=32）和十余个 RectTransform 是逐字段手工修的。
- 历史上一次分支合并把整个 UI 布局覆盖成 1920×1080 横屏，之后花整轮才修回（commit `d1fcb72`）。
- **冲突时逐字段核对，禁止对整文件"接受某一方"。**

### 铁律 4｜不批量重写注释、不做全局改名
- 代码里大量中英混杂注释（如 `//The 速度 at which the 敌人 moves。`）是历史机器翻译遗留。
- 它们无害，但批量重写会产生覆盖全仓库的巨型 diff，掩盖真实改动。**只改你要改的那几行。**

### 铁律 5｜不手改 `.meta`、不提交生成目录
- `.meta` 由 Unity 生成，手改会导致 GUID 冲突、资源引用丢失。
- 不要提交 / 不要动：`Library/`、`Temp/`、`obj/`、`Logs/`、`UserSettings/`。

---

## 3. 环境与运行

### 打开项目
1. Unity Hub 用 **2022.3.62f3c1** 打开 `D:\UnityProjects\Vampire-Survivors`
2. 首次打开会重建 `Library/`，耗时较长，等到编译完成再操作
3. 检查 Console **0 error**，然后按下面的顺序跑场景

### 场景与构建顺序

| 顺序 | 场景 | 职责 |
|:--:|---|---|
| 1 | `Assets/Scenes/Main Menu.unity` | 入口菜单 |
| 2 | `Assets/Scenes/Main.unity` | **实际战斗场景，所有玩法在这里** |
| 3 | `Assets/Scenes/CharacterSelect.unity` | 选角 + 商店 + 金币 |

- `SampleScene.unity` 是旧残留，**不要动也不要删**。
- 完整流程：Main Menu → 选角 → Main → 战斗 → 死亡 → 返回。

### 命令行（路径按本机实际安装位置调整）

```bash
UNITY="C:/Program Files/Unity/Hub/Editor/2022.3.62f3c1/Editor/Unity.exe"
PROJ="D:/UnityProjects/Vampire-Survivors"

# 静默打开并编译（检查是否有编译错误）
"$UNITY" -batchmode -quit -projectPath "$PROJ" -logFile -

# 跑测试（当前无测试用例，加了 PlayMode 测试后才有意义）
"$UNITY" -batchmode -runTests -projectPath "$PROJ" \
         -testPlatform PlayMode -testResults "$PROJ/TestResults.xml" -logFile -

# 出 Android 包
"$UNITY" -batchmode -quit -projectPath "$PROJ" -buildTarget Android \
         -executeMethod BuildScript.Build -logFile -
```

> 注：`BuildScript` 尚不存在，需要时自己加 `Assets/Editor/BuildScript.cs`。

---

## 4. 仓库地图

```
Assets/
  Scenes/          4 个场景（见上表）
  Scripts/
    Core/          伤害与状态地基——**先读这里**
      DamagePipeline.cs      静态伤害管道：base × 角色倍率
      CharacterStatus.cs     状态效果聚合器（挂在 Player / Enemy）
      StatusEffect.cs        单个效果数据（流血/减速…）
      StatType.cs            属性枚举
      IntVariable.cs         HP 容器
    Player/
      PlayerController.cs        移动 + 武器槽 + lastMoveDirection（单例）
      PlayerHealthController.cs  HP / 死亡 / EndLevel（单例，实际生效的 HP）
      PlayerStatController.cs    商店永久属性（等级数组）
    Weapons/
      Weapon.cs                  基类：stats 表 + weaponLevel + EffectSO + CalcDamage()
      CloseAttackWeapon.cs       近战扇形父类
      ProjectileWeapon.cs        投射物父类
      ThrowWeapon.cs             投掷父类
      ZoneWeapon.cs              区域持续伤害
      SpinWeapon.cs              环绕旋转
      WeaponThrower.cs / Projectile.cs
      MonoBehavior/ClawWeapon.cs       爪击
      MonoBehavior/PaperTubeWeapon.cs  纸筒（有脚本，未接解锁）
    Enemy/
      EnemyController.cs     敌人基类（**103 行，所有敌人都用它**）
      EnemySpawner.cs        波次刷怪（WaveInfo：prefab + waveLength + 间隔）
      EnemyDamager.cs / EnemyAnimation.cs
    Managers/
      ExperienceLevelController.cs  经验 / 升级 / 弹面板（单例）
      LevelManager.cs               关卡生命周期、EndLevel
      SFXManager.cs                 音效
    UI/
      UIController.cs                UI 总控（升级面板、金币、计时、暂停）
      VirtualJoystick.cs             全屏浮动摇杆（静态 GetMoveInput）
      LevelUpSellectionButton.cs     升级按钮（**只接受 Weapon 类型，见 §6.1**）
      CharacterSelectManager.cs      选角主界面
      CharacterCardUI.cs / ShopItemUI.cs / DragHandler.cs
      GameDataManager.cs             跨场景存档单例（PlayerPrefs）
      CharacterData.cs               角色 ScriptableObject
      MainMenu.cs / SceneLoadButton.cs / CoinPersistenceBridge.cs
      DamageNumber.cs / DamageNumberController.cs
      PlayerStatUpgradeDisplay.cs / ShopPanelHelper.cs
    Camera/         Camera2DAdapt.cs（竖屏适配）、CameraController.cs
    Collectibles/   ExpPickup / CoinPickup / CoinController
    Effects/ScriptableObject/  EffectSO.cs、DamageMultiplierEffectSO.cs
  Prefabs/
    Enemies/        6 个敌人 prefab（都挂同一个 EnemyController）
    CharacterSelect/  CharacterCard / DotIndicator / ShopItem
    UI/              VirtualJoystick / JoystickBase
    Pickups/         Coin / Experience Pickup
  Editor/
    CharacterSelectUIBuilder.cs      Tools → Build Character Select UI（一键生成选角界面）
    CharacterSelectButtonFixer.cs    Tools → Fix Character Select Buttons
    ChangeFontWindow.cs              批量换字体
```

**敌人 prefab 现状**（重要）：6 个敌人美术都已就位，但**行为完全一致**——全部使用 `EnemyController`，差异只体现在 Inspector 参数（HP / 速度 / 伤害）和美术上。要做"远程攻击""冲锋""格挡"这类差异化行为，必须**新建脚本继承 `EnemyController`**。

---

## 5. 三条核心数据流（代码级）

### 流 1｜输入 → 移动
```
VirtualJoystick.GetMoveInput()  ─有值→ 用摇杆
                                └无值→ Input.GetAxisRaw("Horizontal"/"Vertical")
        ↓
PlayerController.Update()  → transform.position += input * moveSpeed * dt
                           → lastMoveDirection 记录方向（近战武器读它，不是读 Input）
                           → anim.SetBool("isMoving", ...)
```
> 改移动逻辑时注意：`CloseAttackWeapon` 的攻击朝向来自 `PlayerController.instance.lastMoveDirection.x`，破坏这个字段会连带打断近战朝向。

### 流 2｜攻击 → 伤害 → 死亡 → 掉落
```
Weapon.SetStats() → CalcDamage(base) → DamagePipeline.CalculateDamage(base, ownerStatus)
                                              ↓ 乘 DamageMultiplier
                     → EnemyController.TakeDamage(dmg)
                                ↓ health <= 0
                     → Destroy(gameObject)
                     → ExperienceLevelController.SpawnExp(pos, expToGive)
                     → CoinController.DropCoin(pos, coinValue)   // coinDropRate 概率
                     → DamageNumberController.SpawnDamage()
```

### 流 3｜经验 → 升级 → 选面板 → 装武器
```
ExperienceLevelController.GetExp()
   ↓ currentExperience >= expLevels[currentLevel]
LevelUp()
   ↓ Time.timeScale = 0，弹出 levelUpPanel
   ↓ 从 assignedWeapons 随机抽 1 个，再从 unassignedWeapons 补到 3 个
LevelUpSellectionButton.UpdateButtonDisplay(weapon)  ×3
   ↓ 玩家点击
SelectUpgrade() → weapon.LevelUp() 或 PlayerController.AddWeapon(weapon) → timeScale = 1
```
> **初始武器选择复用同一套面板**：`UIController.ShowInitialWeaponSelect()`，由 `PlayerController.Start()` 在 `assignedWeapons` 为空时调用。

---

## 6. 已知架构限制（改之前必须知道）

### 6.1 🔴 升级池硬绑定 `Weapon` 类型
`LevelUpSellectionButton.UpdateButtonDisplay(Weapon)` 和 `ExperienceLevelController.LevelUp()` 里的 `List<Weapon>`，把整个升级系统锁死在武器上。

**后果**：GDD 要求的「哈气升级」「通用属性（移速/HP/攻击力）」**目前根本无法进池**。

**最小改法**（不要重写整个系统）：
1. 抽一个 `UpgradeOption` 轻量结构（标题 / 描述 / 图标 / `Action onSelect` / `bool IsAvailable`）
2. `LevelUpSellectionButton` 增加一个重载 `UpdateButtonDisplay(UpgradeOption)`，内部兼走老路径
3. `ExperienceLevelController` 构造池时把武器和 UpgradeOption 都转成同一个列表

### 6.2 🔴 双轨 HP 系统，未同步
- `PlayerHealthController.currentHealth / maxHealth`（float）——**驱动血条和死亡，真正生效的**
- `CharacterStatus.hp`（IntVariable）——只被状态效果使用

**规则**：任何与 HP 比例相关的计算（如怒气、低血触发）**只能读 `PlayerHealthController`**。读 `CharacterStatus.hp` 会永远拿到满血值。

### 6.3 🔴 击退实现是坏的
`EnemyController.Update()` 中：
```csharp
if (moveSpeed > 0) { moveSpeed = -moveSpeed * 2f; }   // 每帧执行
```
`knockBackCounter` 存续期间每帧执行 → **指数放大 + 逐帧翻符号**（-2v → 4v → -8v…），表现为抽搐抖动，不是干净的后退。且速度方向始终朝玩家，靠负号反向，所以**击退方向不受受击方向控制**。

**任何依赖击退的功能（哈气是第一个）都必须在动手前重写这段。** 建议改成：受击时记录 `Vector2 knockBackDir` + 计时，期间 `velocity = dir * force`（随时间衰减），结束后恢复追踪。

### 6.4 🟠 TextMeshPro 中文不显示
TMP 缺中文字形时直接不渲染。角色选择那套 UI 已全部退回 `UnityEngine.UI.Text` + `GetSafeFont()`。
> 2026-10-31 核查：`Assets/Scripts` 中已找不到 `GetSafeFont`，字体配置位置待确认；见 `.workbuddy/llmwiki/pages/11-known-issues.md` 的 KI-05。
**新加中文 UI 优先用 `UI.Text` 并确认字体含中文字形**；非用 TMP 不可，先确认字体图集。

### 6.5 🟠 `EnemyController.health` 不是 `maxHealth`
它既是当前血量也是初始值。要做血条或"精英血量"时，需要自己补上限字段并在 `Awake/Start` 初始化。

### 6.6 🟠 `.workbuddy/` 被 gitignore
设计文档（GDD、BDD、交接文档、开发日志）**不在版本库里**，只在本地。
→ 依赖设计文档前先确认文件存在；不要把"文档里写的"当成"仓库里有的"。

---

## 7. 常见任务配方

### A. 新增一把武器
1. 新建脚本 `Assets/Scripts/Weapons/MonoBehavior/XxxWeapon.cs`，继承最接近的父类（近战 `CloseAttackWeapon` / 投射 `ProjectileWeapon` / 投掷 `ThrowWeapon` / 区域 `ZoneWeapon` / 环绕 `SpinWeapon`）
2. 填满 `stats` 表的每一级（`upgradeText` 是给玩家看的，必须写清楚）
3. 伤害走 `CalcDamage(baseDamage)`，不要直接写死数字，否则不吃角色加成
4. 做一个 prefab 挂上脚本，**设为 inactive**
5. 把 prefab 拖进 `PlayerController.unassignedWeapons`
6. 验证：开局武器选择面板里能看到它；选完能正常攻击；升到满级不报错

### B. 新增一种敌人
1. **差异化行为** → 新建 `Assets/Scripts/Enemy/XxxEnemy.cs` 继承 `EnemyController`，override 追踪/攻击逻辑
2. **只是数值不同** → 直接复制现有 prefab 改 Inspector，不用写代码
3. 必须设置：`damage`、`health`、`moveSpeed`、`expToGive`、`coinValue`、`coinDropRate`
4. 把 prefab 挂进 `EnemySpawner.waves` 的对应 `WaveInfo`
5. 验证：能追到玩家、能造成伤害、被打死掉经验和金币、被击退不抽搐（见 §6.3）

### C. 新增一个升级选项（非武器类，如哈气/属性）
**当前不可直接实现**，先按 §6.1 做抽象。抽象完成后：
1. 定义选项数据（标题 / 描述 / 图标 / 效果闭包）
2. 加入池，并写清**出现条件**（GDD 5.4 给了每个选项的解锁条件，别自己发明）
3. 验证：升级面板能正常显示 3 个选项；选中后效果立刻生效；选项数不足 3 时按钮正确隐藏

### D. 新增一个主动技能（哈气是最典型的模板）
1. 新建 `Assets/Scripts/Player/XxxSkill.cs`，挂 Player
2. 暴露一个 `TryCast()` 供 UI 按钮调用，内部自己管冷却
3. 命中判定用 `Physics2D.OverlapCircle` / `OverlapCircleAll` + 角度过滤，不要靠碰撞体
4. 伤害走 `DamagePipeline.CalculateDamage(base, characterStatus)`
5. 冷却/数值**查表**，不要写动态公式（便于策划调参和 playtest 对比）
6. 验证：冷却中点击有反馈；数值超出区间不崩；手机拇指够得着按钮

---

## 8. 提交前验证清单

- [ ] Console **0 error**，无新增 warning
- [ ] 三个场景按顺序都能跑通，无空引用
- [ ] 竖屏 1080×1920 下 UI 不越界、不重叠（改 UI 前后各截一张图对比）
- [ ] 手机端摇杆能拖动、按钮能点击（真机或 Unity Remote）
- [ ] 死亡 → 重开 → 再玩一局，状态正确重置
- [ ] `git status` 里没有意外的 `.meta`、`Library/`、`Temp/` 变动
- [ ] 新加的公共字段都在 Inspector 里有合理默认值（不要留 null 让 Unity 自己猜）

---

## 9. Git 约定

```
origin    https://github.com/bryceiiii/Vampire-Survivors.git    ← 我们的 fork
upstream  https://github.com/VampAK1864/Vampire-Survivors.git   ← 原始开源仓库
```

- **提交信息用中文，一句话说清"改了什么"**，与现有历史风格一致（例：`新增爪击攻击动画`、`固定位置的虚拟摇杆改为不固定位置的虚拟摇杆`）
- 一个提交只做一件事。不要把"加功能"和"调 UI 布局"混在一起。
- 不要 `--force` push，不要跳过 hook。
- 合并 `upstream` 前，先单独备份 `Main.unity` 并准备逐字段核对（见铁律 3）。
- 存在多个历史分支：`Wang` / `Wang-backup` / `Wang-fixed` / `Antonis`。合并前先问清楚哪些还活着。

---

## 10. 文档索引（都在 `.workbuddy/`，**不进 git**）

| 文件 | 用途 | 什么时候读 |
|---|---|---|
| `llmwiki/index.md` | **Agent 项目知识库入口**：任务路由 + 事实快照 + 待确认问题 | 接手/动手前先读；按路由选 2–4 页，不要全读 |
| `artifacts/gdd-v1.md` | **GDD v1.0，13 章，唯一设计真相源** | 开工前必读第五章 |
| `artifacts/handoff-dsh.md` | 项目交接文档（环境、坑、第一天上手清单） | 新接手时读 |
| `artifacts/tasks-2026-10-25.md` | 近期任务清单（哈气 6 项） | 决定今天做什么 |
| `artifacts/bdd-features-v1.md` | BDD 行为规格，7 Feature / 32 Scenario | 写测试或验收时读 |
| `artifacts/gdd-demo-v0.5.md` | 早期裁剪版 GDD | 只用于参考实现优先级 |
| `artifacts/gdd-print.html` | GDD 打印排版版 | 评审/打印 |
| `memory/YYYY-MM-DD.md` | 逐日开发记录 | 查"某次改动为什么这么做" |

---

## 11. 当前优先级（P0）

唯一目标：**让「哈气」跑通**。它是设计支柱「越残越愤怒，越愤怒越强大」的唯一载体，而代码里目前 `hiss` / `哈气` / `anger` 全库零命中。

| # | 任务 | 前置条件 |
|:--:|---|---|
| 0 | 修 `EnemyController` 击退（§6.3） | — （哈气的所有手感都建立在它上面） |
| 1 | 怒气数据层：`PlayerHealthController.AngerValue = (1 - currentHealth/maxHealth) * 100` | 读 §6.2 |
| 2 | `HissSkill.cs`：扇形命中 + 怒气查表（GDD 5.3）+ 击退 | 0 完成 |
| 3 | 哈气按钮 + 橙色怒气条（与 HP 条反向增长） | — |
| 4 | 升级池接入哈气选项 | 先做 §6.1 抽象 |

**验收标准不是"代码写完"，而是这三问全是"是"**：
1. 残血时我会不会想主动找怪打？
2. 满血按哈气，我有没有觉得浪费？
3. 手机上拇指够得着按钮吗？

---

## 12. 遇到这些情况，停下来问

- 需要改动 `Main.unity` 的整体布局或 CanvasScaler
- 需要动 `PlayerHealthController` / `CharacterStatus` 的 HP 归属关系
- 需要修改 GDD 里已锁定（v1.0）的规则或数值区间
- 需要合并 `upstream` 或任意非 `main` 分支
- 发现 `.workbuddy/` 里的设计与代码不一致 —— **以 GDD 为准，但要先确认是不是代码已过期**
