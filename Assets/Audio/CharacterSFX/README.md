# 角色 / 怪物音效包（CharacterSFX）

> 原创程序化合成，无第三方采样，可随项目商用。48 kHz / 16-bit / 单声道。

## 角色与游戏素材对照

| # | 角色 | 项目内素材 / Prefab | 声音性格 |
|---|------|--------------------|----------|
| 1 | 耄耋 | `耄耋素材.png` / 玩家 | 暴躁橘猫：爪击干脆、哈气有颗粒和压迫感 |
| 2 | 我的刀盾 | `我的刀盾2.png` / Enemy 1 - FrogSwordAndShield | 憨、肉、湿，拍击像海豹翻身 |
| 3 | 大狗嚼 | `大狗嚼.png` / Enemy 6 - HugeDoge（BOSS） | 巨口、低频、咬合带牙与肉 |
| 4 | 刀盾 | `刀盾 (2).png` / Enemy 2 - SwordAndShield | 金属刀鸣 + 木盾，精英感 |
| 5 | 奶龙 | `奶龙.png` / Enemy 4 - MilkDragon | 卡通 boing、咯咯笑、泄气死亡 |
| 6 | doge | `第2版doge.png` / Enemy 5 - MuscleDoge | 肌肉柴犬：重拳、低沉吠、oof 死亡 |

## 文件清单

| 文件 | 用途 | 时长 |
|------|------|-----:|
| `01_Maodie/SFX_Maodie_Claw_01.wav` | 耄耋 · 爪击 01 · 短促右扫 | 0.30s |
| `01_Maodie/SFX_Maodie_Claw_02.wav` | 耄耋 · 爪击 02 · 重左扫 | 0.34s |
| `01_Maodie/SFX_Maodie_Claw_03.wav` | 耄耋 · 爪击 03 · 双爪快挠 | 0.26s |
| `01_Maodie/SFX_Maodie_Hiss_Short.wav` | 耄耋 · 哈气 · 短警告 | 0.95s |
| `01_Maodie/SFX_Maodie_Hiss_Long.wav` | 耄耋 · 哈气 · 长持续 | 1.85s |
| `01_Maodie/SFX_Maodie_Hiss_Rage.wav` | 耄耋 · 哈气 · 红温爆发 | 1.15s |
| `02_MySwordShield/SFX_MySwordShield_Attack_Flop_01.wav` | 我的刀盾 · 攻击 01 · 拍击 | 0.42s |
| `02_MySwordShield/SFX_MySwordShield_Attack_Flop_02.wav` | 我的刀盾 · 攻击 02 · 重压 | 0.52s |
| `02_MySwordShield/SFX_MySwordShield_Death.wav` | 我的刀盾 · 死亡 · 漏气瘫倒 | 1.25s |
| `03_BigDogChew/SFX_BigDogChew_Attack_Chomp_01.wav` | 大狗嚼 · 攻击 01 · 啃咬 | 0.70s |
| `03_BigDogChew/SFX_BigDogChew_Attack_Chomp_02.wav` | 大狗嚼 · 攻击 02 · 重咬 | 0.88s |
| `03_BigDogChew/SFX_BigDogChew_Attack_Roar.wav` | 大狗嚼 · 攻击 03 · 咆哮 | 1.30s |
| `03_BigDogChew/SFX_BigDogChew_Death.wav` | 大狗嚼 · 死亡 · 巨物崩倒 | 2.30s |
| `04_SwordShield/SFX_SwordShield_Attack_Slash_01.wav` | 刀盾 · 攻击 01 · 挥刀 | 0.45s |
| `04_SwordShield/SFX_SwordShield_Attack_Slash_02.wav` | 刀盾 · 攻击 02 · 重斩 | 0.55s |
| `04_SwordShield/SFX_SwordShield_Block.wav` | 刀盾 · 格挡 · 盾牌弹刀 | 0.65s |
| `04_SwordShield/SFX_SwordShield_Death.wav` | 刀盾 · 死亡 · 惨叫 + 掉刀 | 1.50s |
| `05_MilkDragon/SFX_MilkDragon_Attack_Boing_01.wav` | 奶龙 · 攻击 01 · 弹跳撞 | 0.42s |
| `05_MilkDragon/SFX_MilkDragon_Attack_Boing_02.wav` | 奶龙 · 攻击 02 · 泡泡拳 | 0.48s |
| `05_MilkDragon/SFX_MilkDragon_Laugh.wav` | 奶龙 · 招牌 · 咯咯笑 | 0.85s |
| `05_MilkDragon/SFX_MilkDragon_Death.wav` | 奶龙 · 死亡 · 泄气 | 1.45s |
| `06_Doge/SFX_Doge_Attack_Punch_01.wav` | doge · 攻击 01 · 重拳 | 0.40s |
| `06_Doge/SFX_Doge_Attack_Punch_02.wav` | doge · 攻击 02 · 蓄力重拳 | 0.54s |
| `06_Doge/SFX_Doge_Attack_Bark.wav` | doge · 攻击 03 · 双吠 | 0.60s |
| `06_Doge/SFX_Doge_Death.wav` | doge · 死亡 · 低沉 oof | 1.60s |

## 接入建议（Unity）

1. 全部已设为 **Force To Mono / Decompress On Load / PCM / Preload**，适配 2D 与移动端短音效。
2. 攻击音效随机取 1~3 个变体，并对 `AudioSource.pitch` 做 `Random.Range(0.94f, 1.06f)`，避免机械重复。
3. 耄耋哈气：短警告用于起手，长持续用于蓄力，红温爆发用于低血/怒气满；三者共用一条 AudioSource 并做 `Stop()` 抢占。
4. 死亡音效建议在 `EnemyController` 死亡分支播放，并把对象销毁延后到音效时长（或挂独立 AudioSource 到场景）。
5. BOSS 咆哮/死亡可走独立 AudioSource，音量比杂兵高 2~4 dB，并加极轻的低通（约 12 kHz）贴合移动端小喇叭。

## 重新生成 / 调参

运行 Unity 菜单 **Tools → Audio → Generate Character SFX**，会覆盖本目录并重建试听页。
生成器：`Assets/Editor/CharacterSfxGenerator.cs`。每个角色的音色参数都在对应函数里，改参数即可重生成。

## 版权

全部由振荡器 / 噪声 / 滤波器实时合成，不含任何现成录音采样，无第三方授权负担。
