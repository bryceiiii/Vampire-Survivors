# 角色 / 怪物音效包（CharacterSFX）

> 本轮已把 01–04 换成你提供的网络梗音频，只做**剪辑 / 降噪容错 / 转单声道 / 统一响度**，不再合成任何声音。
> 05 奶龙、06 doge 暂时保留上一版合成占位，等你补素材后替换。

## 素材来源与映射

| 你提供的文件 | 落到项目 | 处理 |
|---|---|---|
| `爪击音频.mp3` | `01_Maodie/SFX_Maodie_Claw.wav` | 去头尾静音，保留原爪击质感 |
| `耄耋哈气音频.mp3` | `01_Maodie/SFX_Maodie_Hiss.wav` | 去头尾静音，保留换气颗粒 |
| `我的刀盾音频.mp3` | `02_MySwordShield/SFX_MySwordShield_Attack.wav` | 整段语音；尾段单独切为死亡 |
| `比比拉布（蛤蟆刀盾）音频.mp3` | `04_SwordShield/SFX_SwordShield_Attack.wav` | 整段语音；尾段单独切为死亡 |
| `大狗叫音频.mp3` | `03_BigDogChew/SFX_BigDogChew_Attack.wav` + `_Death.wav` | 第一声吠作攻击，连续吠叫作死亡 |

> ⚠️ 映射假设：按你列的清单顺序，把「比比拉布（蛤蟆刀盾）」归到 4 号 **刀盾**。
> 如果它其实属于 2 号 **我的刀盾**，把 `04_SwordShield` 里两个文件移到 `02_MySwordShield` 即可，文件名不用改。

## 文件清单（当前生效）

| 文件 | 用途 | 时长 | 来源 |
|---|---|---:|---|
| `01_Maodie/SFX_Maodie_Claw.wav` | 耄耋 · 爪击 | 0.42s | 真实素材 |
| `01_Maodie/SFX_Maodie_Hiss.wav` | 耄耋 · 哈气 | 1.07s | 真实素材 |
| `02_MySwordShield/SFX_MySwordShield_Attack.wav` | 我的刀盾 · 攻击/语音 | 1.22s | 真实素材 |
| `02_MySwordShield/SFX_MySwordShield_Death.wav` | 我的刀盾 · 死亡（尾段） | 0.46s | 真实素材剪辑 |
| `03_BigDogChew/SFX_BigDogChew_Attack.wav` | 大狗嚼 · 攻击（单声吠） | 0.46s | 真实素材剪辑 |
| `03_BigDogChew/SFX_BigDogChew_Death.wav` | 大狗嚼 · 死亡/连续吠 | 2.32s | 真实素材 |
| `04_SwordShield/SFX_SwordShield_Attack.wav` | 刀盾 · 攻击/语音（比比拉布） | 0.84s | 真实素材 |
| `04_SwordShield/SFX_SwordShield_Death.wav` | 刀盾 · 死亡（尾段） | 0.34s | 真实素材剪辑 |
| `05_MilkDragon/*.wav` | 奶龙 · 4 条 | — | **合成占位，待替换** |
| `06_Doge/*.wav` | doge · 4 条 | — | **合成占位，待替换** |

## 还缺的两组

- **奶龙**：没有对应素材，当前是上一版合成的 boing / 笑声 / 泄气死亡。
- **doge**：没有对应素材，当前是合成的重拳 / 双吠 / oof 死亡；`大狗叫` 已给大狗嚼，不建议重复用。

把这两组音频丢进 `C:\Users\Administrator\桌面\素材\音频` 后告诉我，我按同样流程替换。

## 处理参数

- 源文件：44.1 kHz 立体声 MP3 → 48 kHz / 16-bit / 单声道 WAV
- 去头尾静音：10 ms 短窗 RMS 门限，保留约 10 ms 前垫、30 ms 尾垫
- 响度：按 RMS 0.18–0.22 归一，峰值上限 0.95，避免哈气/狗吠过爆
- 3 ms 淡入 / 20 ms 淡出，防爆音
- Unity 导入：`Force To Mono / Decompress On Load / PCM / Preload`

## 游戏内接入

已接入 `Main` 场景，没有改 `SFXManager` 原来的 11 条索引音源，也没有动 Canvas/布局。

| 入口 | 行为 |
|---|---|
| 耄耋爪击 | `CloseAttackWeapon` 新增 `PlayAttackSfx()` 钩子；`ClawWeapon` 覆盖后播放 `SFX_Maodie_Claw`，带 ±3% 随机音高 |
| 耄耋哈气 | `CharacterSfxPlayer.PlayHiss()`；哈气技能尚未实现，编辑器/开发包内按 **H** 试听 |
| 敌人攻击 | `EnemySfxProfile.OnCollisionEnter2D`：撞到 Player 且冷却结束播放 |
| 敌人死亡 | `EnemySfxProfile.Update` 检测 `health <= 0` 时播放；`EnemyController` 发现该敌人有专属死亡音就跳过旧的索引 0 |
| 播放器 | `/SFX Manager` 上新增 `CharacterSfxPlayer`，8 条 2D AudioSource 轮换，`volume` 默认 0.9 |

Prefab 与音效类型：

| Prefab | EnemySfxKind |
|---|---|
| Enemy 1 - FrogSwordAndShield | MySwordShield |
| Enemy 2 - SwordAndShield | SwordShield |
| Enemy 3 - Blue Slime | BlueSlime（无专属音，走旧通用死亡音兜底） |
| Enemy 4 - MilkDragon | MilkDragon（占位） |
| Enemy 5 - MuscleDoge | Doge（占位） |
| Enemy 6 - HugeDoge | BigDogChew |

新增敌人时：在 prefab 根节点加 `EnemySfxProfile`，`kind` 选对应类型即可；没有专属音频就留 `None`，会继续用旧通用死亡音。

## 备份与溯源

- 原始 5 条 MP3 保留在 `Assets/Audio/CharacterSFX/_Source/`，可随时重切。
- 上一版合成 WAV 备份在 `Temp/CharacterSFX_Generated_Backup/`（不在 Assets 内，不会进包）。`02/03/04` 的旧死亡槽位与新文件同名，未保留旧合成版。
- 这些 WAV 现在已被 `Main` 场景的 `CharacterSfxPlayer` 引用；改名/移动需要同步更新 Inspector 引用。

## 试听

项目根目录的 `CharacterSFX_Preview.html` 已更新，真实素材与占位分开标注，浏览器直接播。
