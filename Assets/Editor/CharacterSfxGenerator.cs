using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 角色/怪物音效生成器（原创程序化合成，无第三方采样）。
/// 菜单：Tools → Audio → Generate Character SFX
/// 输出：Assets/Audio/CharacterSFX/ + 项目根目录 CharacterSFX_Preview.html
/// </summary>
public static class CharacterSfxGenerator
{
    const int SR = 48000;
    static System.Random rng = new System.Random(20261102);

    enum FilterType { Lowpass, Highpass, Bandpass, Peak }

    class Entry
    {
        public string RelPath;
        public string Character;
        public string Title;
        public string Desc;
        public float[] Data;
        public float Peak;
        public float Rms;
        public float Centroid;
    }

    [MenuItem("Tools/Audio/Generate Character SFX")]
    public static void MenuGenerate()
    {
        string report = GenerateAll();
        Debug.Log(report);
    }

    public static string GenerateAll()
    {
        string root = Path.Combine(Application.dataPath, "Audio", "CharacterSFX");
        Directory.CreateDirectory(root);

        var entries = new List<Entry>();

        void Add(string folder, string file, string character, string title, string desc, float[] data, float peakTarget = 0.93f)
        {
            var dir = Path.Combine(root, folder);
            Directory.CreateDirectory(dir);
            Master(data, peakTarget);
            string full = Path.Combine(dir, file);
            WriteWav(full, data);
            string rel = "Assets/Audio/CharacterSFX/" + folder + "/" + file;
            entries.Add(new Entry
            {
                RelPath = rel,
                Character = character,
                Title = title,
                Desc = desc,
                Data = data,
                Peak = PeakOf(data),
                Rms = RmsOf(data),
                Centroid = CentroidOf(data)
            });
        }

        // ============ 1. 耄耋（暴躁橘猫） ============
        Add("01_Maodie", "SFX_Maodie_Claw_01.wav", "耄耋", "爪击 01 · 短促右扫",
            "亮、快、带破空撕裂感，适合普通攻速。", CatClaw(0), 0.9f);
        Add("01_Maodie", "SFX_Maodie_Claw_02.wav", "耄耋", "爪击 02 · 重左扫",
            "更低更厚，带一点身体发力，适合第三段/暴击。", CatClaw(1), 0.9f);
        Add("01_Maodie", "SFX_Maodie_Claw_03.wav", "耄耋", "爪击 03 · 双爪快挠",
            "更短更碎，两组爪痕叠在一起，适合高攻速。", CatClaw(2), 0.88f);

        Add("01_Maodie", "SFX_Maodie_Hiss_Short.wav", "耄耋", "哈气 · 短警告",
            "0.95s，炸毛警告。起音有喷口，主体是带颗粒的宽频气流。", CatHiss(0.95, 0.25f), 0.8f);
        Add("01_Maodie", "SFX_Maodie_Hiss_Long.wav", "耄耋", "哈气 · 长持续",
            "1.85s，持续威吓。音量缓慢上顶后收，适合蓄力/领域技能。", CatHiss(1.85, 0.45f), 0.8f);
        Add("01_Maodie", "SFX_Maodie_Hiss_Rage.wav", "耄耋", "哈气 · 红温爆发",
            "1.15s，气声下叠加 90Hz 低频咆哮，低血/红温专用。", CatHiss(1.15, 1.0f), 0.84f);

        // ============ 2. 我的刀盾（海豹脸 cheems） ============
        Add("02_MySwordShield", "SFX_MySwordShield_Attack_Flop_01.wav", "我的刀盾", "攻击 01 · 拍击",
            "肉感湿拍 + 低频闷响，憨但疼。", Flop(0.42, 1.0f, 0), 0.93f);
        Add("02_MySwordShield", "SFX_MySwordShield_Attack_Flop_02.wav", "我的刀盾", "攻击 02 · 重压",
            "更慢更重，带橡胶挤压尾音，适合冲锋/扑倒。", Flop(0.52, 1.25f, 1), 0.93f);
        Add("02_MySwordShield", "SFX_MySwordShield_Death.wav", "我的刀盾", "死亡 · 漏气瘫倒",
            "滑稽下行吱叫 + 噗通倒地 + 漏气，符合憨憨气质。", SealDeath(), 0.9f);

        // ============ 3. 大狗嚼（BOSS） ============
        Add("03_BigDogChew", "SFX_BigDogChew_Attack_Chomp_01.wav", "大狗嚼", "攻击 01 · 啃咬",
            "吸气→双排牙咬合→湿肉挤压→低吼尾，0.7s。", Chomp(0.7, 1.0f, 0), 0.94f);
        Add("03_BigDogChew", "SFX_BigDogChew_Attack_Chomp_02.wav", "大狗嚼", "攻击 02 · 重咬",
            "更慢更重、下颌更响，适合二阶段。", Chomp(0.88, 1.3f, 1), 0.94f);
        Add("03_BigDogChew", "SFX_BigDogChew_Attack_Roar.wav", "大狗嚼", "攻击 03 · 咆哮",
            "1.3s 低频咆哮，带胸腔失真，用于冲锋预警。", BossRoar(), 0.94f);
        Add("03_BigDogChew", "SFX_BigDogChew_Death.wav", "大狗嚼", "死亡 · 巨物崩倒",
            "2.3s：咆哮下坠→内脏咕噜→砸地→最后漏气，压轴但带一点荒诞。", BossDeath(), 0.94f);

        // ============ 4. 刀盾（持刀举盾 doge） ============
        Add("04_SwordShield", "SFX_SwordShield_Attack_Slash_01.wav", "刀盾", "攻击 01 · 挥刀",
            "金属刀风 + 高频颤鸣，短促利落。", Slash(0), 0.93f);
        Add("04_SwordShield", "SFX_SwordShield_Attack_Slash_02.wav", "刀盾", "攻击 02 · 重斩",
            "更长的刀鸣与低频蓄力，适合精英重击。", Slash(1), 0.93f);
        Add("04_SwordShield", "SFX_SwordShield_Block.wav", "刀盾", "格挡 · 盾牌弹刀",
            "非对称金属 clang + 木盾闷响，正面格挡反馈。", ShieldBlock(), 0.93f);
        Add("04_SwordShield", "SFX_SwordShield_Death.wav", "刀盾", "死亡 · 惨叫 + 掉刀",
            "短促狗叫下行 + 刀盾落地金属碰撞 + 倒地。", SwordShieldDeath(), 0.92f);

        // ============ 5. 奶龙 ============
        Add("05_MilkDragon", "SFX_MilkDragon_Attack_Boing_01.wav", "奶龙", "攻击 01 · 弹跳撞",
            "卡通 boing：上滑再回落，轻飘、好笑、不吓人。", MilkBoing(0), 0.92f);
        Add("05_MilkDragon", "SFX_MilkDragon_Attack_Boing_02.wav", "奶龙", "攻击 02 · 泡泡拳",
            "更低的 bloop + 泡泡破裂，适合拳击奶龙。", MilkBoing(1), 0.92f);
        Add("05_MilkDragon", "SFX_MilkDragon_Laugh.wav", "奶龙", "招牌 · 咯咯笑",
            "四连 giggles，音高逐级上扬，远程笑声波前摇。", MilkLaugh(), 0.9f);
        Add("05_MilkDragon", "SFX_MilkDragon_Death.wav", "奶龙", "死亡 · 泄气",
            "卡通下坠哇哇叫 + 气球漏气 + 小爆音。", MilkDeath(), 0.9f);

        // ============ 6. doge（肌肉柴犬） ============
        Add("06_Doge", "SFX_Doge_Attack_Punch_01.wav", "doge", "攻击 01 · 重拳",
            "拳风 + 低频冲击 + 极短闷哼，肌肉感。", DogePunch(0), 0.94f);
        Add("06_Doge", "SFX_Doge_Attack_Punch_02.wav", "doge", "攻击 02 · 蓄力重拳",
            "更长的拳风、更沉的落点，适合冲锋终结。", DogePunch(1), 0.94f);
        Add("06_Doge", "SFX_Doge_Attack_Bark.wav", "doge", "攻击 03 · 双吠",
            "两声低沉 woof，带胸腔共鸣，用于威慑/召唤。", DogeBark(), 0.93f);
        Add("06_Doge", "SFX_Doge_Death.wav", "doge", "死亡 · 低沉 oof",
            "1.6s：下行 oof + 巨物倒地 + 尾巴有气无力的 wow。", DogeDeath(), 0.92f);

        AssetDatabase.Refresh();

        var sb = new StringBuilder();
        sb.AppendLine("CharacterSFX generated: " + entries.Count + " files");
        sb.AppendLine("root: " + root);
        foreach (var e in entries)
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-58} {1,5:0.00}s  peak {2:0.00}  rms {3:0.000}  centroid {4,5:0}Hz",
                Path.GetFileName(e.RelPath), e.Data.Length / (float)SR, e.Peak, e.Rms, e.Centroid));

        ApplyImportSettings(entries);
        WriteReadme(root, entries);
        string html = WritePreview(root, entries);
        string sheet = RenderWaveformSheet(entries);

        sb.AppendLine("preview: " + html);
        sb.AppendLine("waveforms: " + sheet);
        sb.AppendLine("import: mono / DecompressOnLoad / PCM / preload");
        return sb.ToString();
    }

    // =====================================================================
    //  音效设计
    // =====================================================================

    /// <summary>猫爪破空。variant 0/1/2。</summary>
    static float[] CatClaw(int variant)
    {
        rng = new System.Random(1100 + variant);
        double dur = variant == 0 ? 0.30 : variant == 1 ? 0.34 : 0.26;
        int n = (int)(dur * SR);
        var b = new float[n];

        // 1) 主破空：带通从高扫到低
        var air = White(n);
        float from = variant == 0 ? 4600 : variant == 1 ? 3600 : 5200;
        float to = variant == 0 ? 950 : variant == 1 ? 650 : 1200;
        var bp = BandSweep(air, from, to, 1.25f, 0.65f);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            double e = Math.Exp(-t * (variant == 2 ? 13 : 9)) * Smooth(Math.Min(1, t / 0.008));
            bp[i] *= (float)e;
        }
        AddAt(b, bp, 0, 1.0f);

        // 2) 高频裂帛
        var hi = White(n);
        Filter(hi, FilterType.Highpass, 4200, 0.6f);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            hi[i] *= (float)(Math.Exp(-t * 75) * Smooth(Math.Min(1, t / 0.003)));
        }
        AddAt(b, hi, 0, 0.55f);

        // 3) 爪尖颗粒（3~5 个小爆点）
        int grains = variant == 2 ? 5 : 3;
        for (int g = 0; g < grains; g++)
        {
            int gl = (int)(0.012 * SR);
            var gr = White(gl);
            Filter(gr, FilterType.Bandpass, 5200f + (float)rng.NextDouble() * 1800f, 1.6f);
            for (int i = 0; i < gl; i++)
                gr[i] *= (float)Math.Exp(-i / (0.0025 * SR));
            AddAt(b, gr, 0.025 + g * (0.018 + rng.NextDouble() * 0.02), 0.5f);
        }

        // 4) 身体发力
        var th = Thump(0.14, variant == 1 ? 135 : 160, 62, 34, 0.55f);
        AddAt(b, th, 0.012, 0.45f);

        SoftClip(b, 1.25f);
        return b;
    }

    /// <summary>猫哈气。rage 0~1。</summary>
    static float[] CatHiss(double dur, float rage)
    {
        rng = new System.Random(2200 + (int)(rage * 100));
        int n = (int)(dur * SR);
        var b = White(n);

        // 宽频气流塑形
        Filter(b, FilterType.Highpass, 850, 0.7f);
        Filter(b, FilterType.Lowpass, 11500, 0.7f);
        Filter(b, FilterType.Peak, 2100, 0.9f, 6.5f);
        Filter(b, FilterType.Peak, 3900, 1.1f, 5.5f);
        Filter(b, FilterType.Peak, 6300, 1.2f, 4.5f);
        Filter(b, FilterType.Peak, 8800, 1.4f, 2.5f);

        // 颗粒感：低频噪声调幅 + 生理性抖动 + 慢速起伏 + 换气小停顿
        var rasp = Pink(n);
        Filter(rasp, FilterType.Lowpass, 48, 0.7f);
        Normalize(rasp, 1f);

        var slow = Pink(n);
        Filter(slow, FilterType.Lowpass, 3.2f, 0.7f);
        Normalize(slow, 1f);

        var gaps = new float[n];
        for (int i = 0; i < n; i++) gaps[i] = 1f;
        int gapCount = Math.Max(2, (int)(dur * 3.2));
        for (int g = 0; g < gapCount; g++)
        {
            double at = 0.12 + rng.NextDouble() * Math.Max(0.05, dur - 0.28);
            double width = 0.018 + rng.NextDouble() * 0.03;
            int s0 = (int)(at * SR);
            int gl = (int)(width * SR);
            for (int i = 0; i < gl; i++)
            {
                double u = (double)i / Math.Max(1, gl);
                double dip = 1 - 0.38 * Math.Sin(Math.PI * u);
                int j = s0 + i;
                if (j >= 0 && j < n) gaps[j] *= (float)dip;
            }
        }

        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            float mod = 1f + rage * 0.55f * rasp[i] + 0.10f * (float)Math.Sin(2 * Math.PI * (36 + rage * 16) * t);
            double e = Smooth(Math.Min(1, t / 0.035)) * Smooth(Math.Min(1, (dur - t) / 0.30));
            e *= 0.78 + 0.22 * Math.Min(1, t / 0.18);
            e *= 1.0 - 0.20 * Math.Min(1, t / dur);
            b[i] *= (float)e * Math.Max(0.30f, mod) * (1f + 0.14f * slow[i]) * gaps[i];
        }

        // 起音喷口
        int cn = (int)(0.014 * SR);
        var click = White(cn);
        Filter(click, FilterType.Highpass, 2400, 0.7f);
        for (int i = 0; i < cn; i++) click[i] *= (float)Math.Exp(-i / (0.003 * SR));
        AddAt(b, click, 0, 0.7f);

        // 红温：叠加低频咆哮
        if (rage > 0.5f)
        {
            int gn = n;
            var growl = new float[gn];
            double ph = 0;
            for (int i = 0; i < gn; i++)
            {
                double t = (double)i / SR;
                double f = 96 - 18 * Math.Min(1, t / dur);
                ph += f / SR;
                growl[i] = (float)((2 * (ph - Math.Floor(ph)) - 1) * 0.7 +
                                   (rng.NextDouble() * 2 - 1) * 0.25);
            }
            Filter(growl, FilterType.Lowpass, 620, 0.9f);
            Filter(growl, FilterType.Peak, 300, 1.2f, 6f);
            for (int i = 0; i < gn; i++)
            {
                double t = (double)i / SR;
                double e = Smooth(Math.Min(1, t / 0.06)) * Smooth(Math.Min(1, (dur - t) / 0.22));
                growl[i] *= (float)(e * (0.65 + 0.35 * Math.Sin(2 * Math.PI * 19 * t)));
            }
            AddAt(b, growl, 0.03, 0.55f * rage);
        }

        return b;
    }

    /// <summary>我的刀盾：拍击/压击。</summary>
    static float[] Flop(double dur, float weight, int variant)
    {
        rng = new System.Random(3300 + variant);
        int n = (int)(dur * SR);
        var b = new float[n];

        float hitAt = 0.03f;
        var th = Thump(0.28, 105 * weight, 48, 16, 1.0f);
        AddAt(b, th, hitAt, 0.95f);

        // 湿拍
        var slap = White(n);
        Filter(slap, FilterType.Bandpass, 720, 0.8f);
        Filter(slap, FilterType.Peak, 1400, 1.0f, 4f);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            slap[i] *= (float)(Math.Exp(-t * 34) * Smooth(Math.Min(1, t / 0.004)));
        }
        AddAt(b, slap, hitAt, 0.75f);

        // 橡胶挤压
        int rn = (int)(0.20 * SR);
        var rub = new float[rn];
        double ph = 0;
        for (int i = 0; i < rn; i++)
        {
            double t = (double)i / SR;
            double f = 250 - 150 * Math.Min(1, t / 0.20);
            f *= 1 + 0.08 * Math.Sin(2 * Math.PI * 26 * t);
            ph += 2 * Math.PI * f / SR;
            rub[i] = (float)(Math.Sin(ph) * Math.Exp(-t * 12) * 0.55);
        }
        AddAt(b, rub, hitAt + 0.01, 0.55f);

        // 空气被挤出的尾巴
        var puff = White((int)(0.16 * SR));
        Filter(puff, FilterType.Highpass, 1200, 0.7f);
        for (int i = 0; i < puff.Length; i++)
            puff[i] *= (float)Math.Exp(-i / (0.05 * SR));
        AddAt(b, puff, hitAt + 0.03, 0.25f);

        SoftClip(b, 1.1f);
        return b;
    }

    static float[] SealDeath()
    {
        rng = new System.Random(3400);
        int n = (int)(1.25 * SR);
        var b = new float[n];

        // 下行吱叫
        var squeak = Voice(0.85, 900, 240, 950, 2100, 0.18f, 0.10f, 3.4f, 21f, 0.045f, 1.3f);
        AddAt(b, squeak, 0.02, 0.8f);

        // 瘫倒
        var flop = Flop(0.5, 1.1f, 1);
        AddAt(b, flop, 0.28, 0.8f);

        // 漏气
        int ln = (int)(0.7 * SR);
        var leak = White(ln);
        Filter(leak, FilterType.Highpass, 1600, 0.7f);
        Filter(leak, FilterType.Bandpass, 3800, 0.6f);
        for (int i = 0; i < ln; i++)
        {
            double t = (double)i / SR;
            leak[i] *= (float)(Math.Exp(-t * 4.2) * (0.6 + 0.4 * Math.Sin(2 * Math.PI * 7 * t)));
        }
        AddAt(b, leak, 0.42, 0.28f);

        // 收尾小爆音
        var pop = Thump(0.10, 260, 70, 30, 0.5f);
        AddAt(b, pop, 1.02, 0.4f);

        SoftClip(b, 1.1f);
        return b;
    }

    static float[] Chomp(double dur, float weight, int variant)
    {
        rng = new System.Random(4400 + variant);
        int n = (int)(dur * SR);
        var b = new float[n];
        float hit = 0.11f;

        // 吸气预警
        var pre = White((int)(hit * SR + 0.02 * SR));
        var prebp = BandSweep(pre, 600, 2600, 0.9f, 0.5f);
        for (int i = 0; i < prebp.Length; i++)
        {
            double t = (double)i / SR;
            prebp[i] *= (float)(Math.Pow(Math.Min(1, t / hit), 2.2) * 0.5);
        }
        AddAt(b, prebp, 0, 0.45f);

        // 主体冲击
        var th = Thump(0.42, 86 * weight, 40, 11, 1.15f);
        AddAt(b, th, hit, 1.0f);

        // 双排牙咬合
        for (int k = 0; k < 3; k++)
        {
            int tn = (int)(0.03 * SR);
            var teeth = White(tn);
            Filter(teeth, FilterType.Bandpass, 2900 + k * 500, 1.4f);
            for (int i = 0; i < tn; i++)
                teeth[i] *= (float)Math.Exp(-i / (0.004 * SR));
            AddAt(b, teeth, hit + k * 0.035 * weight, 0.55f);

            var tick = new float[(int)(0.03 * SR)];
            double ph = 0;
            for (int i = 0; i < tick.Length; i++)
            {
                double t = (double)i / SR;
                ph += 2 * Math.PI * (3100 + k * 600) / SR;
                tick[i] = (float)(Math.Sin(ph) * Math.Exp(-t * 90) * 0.35);
            }
            AddAt(b, tick, hit + k * 0.035 * weight, 0.5f);
        }

        // 湿肉
        int wn = (int)(0.30 * SR);
        var wet = White(wn);
        Filter(wet, FilterType.Lowpass, 900, 0.8f);
        Filter(wet, FilterType.Peak, 380, 1.0f, 5f);
        for (int i = 0; i < wn; i++)
        {
            double t = (double)i / SR;
            wet[i] *= (float)(Math.Exp(-t * 12) * Smooth(Math.Min(1, t / 0.01)));
        }
        AddAt(b, wet, hit + 0.01, 0.65f);

        // 低吼尾
        var growl = Voice(0.45, 78, 58, 320, 780, 0.32f, 0.22f, 4.5f, 17f, 0.03f, 1.0f);
        AddAt(b, growl, hit + 0.07, 0.5f);

        SoftClip(b, 1.6f);
        return b;
    }

    static float[] BossRoar()
    {
        rng = new System.Random(4500);
        int n = (int)(1.3 * SR);
        var b = new float[n];

        var growl = Voice(1.22, 112, 68, 340, 920, 0.38f, 0.30f, 1.4f, 13f, 0.03f, 0.7f);
        for (int i = 0; i < growl.Length; i++)
        {
            double t = (double)i / SR;
            double e = Smooth(Math.Min(1, t / 0.07)) * Smooth(Math.Min(1, (1.22 - t) / 0.30));
            growl[i] *= (float)(e * (0.8 + 0.2 * Math.Sin(2 * Math.PI * 13 * t)));
        }
        AddAt(b, growl, 0.02, 0.9f);

        // 胸腔次低频
        int sn = n;
        var sub = new float[sn];
        double ph = 0;
        for (int i = 0; i < sn; i++)
        {
            double t = (double)i / SR;
            double f = 58 - 12 * Math.Min(1, t / 1.3);
            ph += 2 * Math.PI * f / SR;
            double e = Smooth(Math.Min(1, t / 0.09)) * Smooth(Math.Min(1, (1.3 - t) / 0.4));
            sub[i] = (float)(Math.Sin(ph) * e * 0.55);
        }
        AddAt(b, sub, 0, 0.7f);

        // 气流
        var breath = White(n);
        Filter(breath, FilterType.Bandpass, 1500, 0.7f);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            breath[i] *= (float)(Smooth(Math.Min(1, t / 0.12)) * Smooth(Math.Min(1, (1.3 - t) / 0.35)) * 0.3);
        }
        AddAt(b, breath, 0, 0.5f);

        SoftClip(b, 2.2f);
        return b;
    }

    static float[] BossDeath()
    {
        rng = new System.Random(4600);
        int n = (int)(2.3 * SR);
        var b = new float[n];

        // 长咆哮下坠
        var roar = Voice(1.55, 150, 48, 300, 760, 0.4f, 0.25f, 1.1f, 9f, 0.035f, 1.2f);
        for (int i = 0; i < roar.Length; i++)
        {
            double t = (double)i / SR;
            double e = Smooth(Math.Min(1, t / 0.05)) * Smooth(Math.Min(1, (1.55 - t) / 0.4));
            roar[i] *= (float)(e * (0.75 + 0.25 * Math.Sin(2 * Math.PI * 9 * t)));
        }
        AddAt(b, roar, 0.02, 0.95f);

        // 咕噜/吞咽
        for (int g = 0; g < 3; g++)
        {
            var gurgle = Voice(0.28, 95 - g * 12, 60, 280, 600, 0.5f, 0.3f, 6f, 7f, 0.1f, 1f);
            AddAt(b, gurgle, 0.35 + g * 0.28, 0.35f);
        }

        // 砸地
        var slam = Thump(0.7, 70, 32, 8, 1.3f);
        AddAt(b, slam, 1.12, 1.0f);
        var debris = White((int)(0.35 * SR));
        Filter(debris, FilterType.Lowpass, 500, 0.7f);
        for (int i = 0; i < debris.Length; i++)
            debris[i] *= (float)Math.Exp(-i / (0.08 * SR));
        AddAt(b, debris, 1.12, 0.5f);

        // 最后漏气（荒诞收尾）
        int ln = (int)(0.75 * SR);
        var leak = White(ln);
        Filter(leak, FilterType.Bandpass, 2400, 0.7f);
        for (int i = 0; i < ln; i++)
        {
            double t = (double)i / SR;
            double f = 1 + 0.05 * Math.Sin(2 * Math.PI * 9 * t);
            leak[i] *= (float)(Math.Exp(-t * 3.4) * f);
        }
        AddAt(b, leak, 1.45, 0.30f);

        var whine = Voice(0.7, 520, 110, 900, 1900, 0.1f, 0.05f, 2.2f, 8f, 0.03f, 1.6f);
        AddAt(b, whine, 1.42, 0.35f);

        var finalPop = Thump(0.14, 180, 55, 26, 0.6f);
        AddAt(b, finalPop, 2.12, 0.4f);

        SoftClip(b, 1.8f);
        return b;
    }

    static float[] Slash(int variant)
    {
        rng = new System.Random(5500 + variant);
        double dur = variant == 0 ? 0.45 : 0.55;
        int n = (int)(dur * SR);
        var b = new float[n];

        // 刀风
        var air = White(n);
        var bp = BandSweep(air, variant == 0 ? 5600 : 5000, variant == 0 ? 900 : 700, 1.0f, 0.7f);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            bp[i] *= (float)(Smooth(Math.Min(1, t / 0.01)) * Math.Exp(-t * (variant == 0 ? 8 : 6)));
        }
        AddAt(b, bp, 0, 0.95f);

        // 金属颤鸣
        float[] partials = { 2580f, 3420f, 4710f, 6180f, 7420f };
        var metal = Metal(dur, partials, 0.38f, variant == 0 ? 9f : 7f, 5500 + variant);
        for (int i = 0; i < metal.Length; i++)
        {
            double t = (double)i / SR;
            metal[i] *= (float)(Smooth(Math.Min(1, t / 0.004)) * Math.Exp(-t * 3.5));
        }
        AddAt(b, metal, 0.004, 0.55f);

        // 起手爆点
        var tick = White((int)(0.012 * SR));
        Filter(tick, FilterType.Highpass, 6000, 0.7f);
        for (int i = 0; i < tick.Length; i++) tick[i] *= (float)Math.Exp(-i / (0.0025 * SR));
        AddAt(b, tick, 0.006, 0.45f);

        if (variant == 1)
        {
            var th = Thump(0.2, 120, 55, 20, 0.6f);
            AddAt(b, th, 0.01, 0.5f);
        }

        SoftClip(b, 1.2f);
        return b;
    }

    static float[] ShieldBlock()
    {
        rng = new System.Random(5600);
        int n = (int)(0.65 * SR);
        var b = new float[n];

        float[] partials = { 1180f, 1790f, 2660f, 3910f, 5230f, 6880f };
        var clang = Metal(0.6, partials, 0.5f, 6.5f, 5601);
        for (int i = 0; i < clang.Length; i++)
        {
            double t = (double)i / SR;
            clang[i] *= (float)(Smooth(Math.Min(1, t / 0.002)) * Math.Exp(-t * 1.2));
        }
        AddAt(b, clang, 0, 0.9f);

        var th = Thump(0.22, 120, 55, 18, 0.9f);
        AddAt(b, th, 0.002, 0.8f);

        // 木盾闷响
        int wn = (int)(0.12 * SR);
        var wood = White(wn);
        Filter(wood, FilterType.Bandpass, 520, 1.4f);
        for (int i = 0; i < wn; i++) wood[i] *= (float)Math.Exp(-i / (0.02 * SR));
        AddAt(b, wood, 0.004, 0.55f);

        SoftClip(b, 1.1f);
        return b;
    }

    static float[] SwordShieldDeath()
    {
        rng = new System.Random(5700);
        int n = (int)(1.5 * SR);
        var b = new float[n];

        var yelp = Voice(0.42, 760, 300, 900, 1950, 0.25f, 0.16f, 4.0f, 23f, 0.05f, 1.2f);
        AddAt(b, yelp, 0.02, 0.8f);

        // 刀盾落地
        for (int k = 0; k < 4; k++)
        {
            float[] fr = { 1400f + k * 380f, 2350f + k * 410f, 3700f + k * 300f, 5200f + k * 250f };
            var ping = Metal(0.28, fr, 0.22f, 14f, 5710 + k);
            AddAt(b, ping, 0.22 + k * 0.055 + rng.NextDouble() * 0.03, 0.55f);
        }

        var thud = Thump(0.35, 95, 45, 13, 0.9f);
        AddAt(b, thud, 0.35, 0.8f);

        var puff = White((int)(0.2 * SR));
        Filter(puff, FilterType.Lowpass, 700, 0.7f);
        for (int i = 0; i < puff.Length; i++) puff[i] *= (float)Math.Exp(-i / (0.05 * SR));
        AddAt(b, puff, 0.36, 0.3f);

        SoftClip(b, 1.2f);
        return b;
    }

    static float[] MilkBoing(int variant)
    {
        rng = new System.Random(6600 + variant);
        double dur = variant == 0 ? 0.42 : 0.48;
        int n = (int)(dur * SR);
        var b = new float[n];

        if (variant == 0)
        {
            AddChirp(b, 0.00, 0.10, 280, 640, 0.55f, 0.003f, 6f);
            AddChirp(b, 0.09, 0.17, 640, 210, 0.5f, 0.003f, 4f);
            AddChirp(b, 0.24, 0.08, 300, 520, 0.25f, 0.004f, 8f);
        }
        else
        {
            AddChirp(b, 0.00, 0.14, 190, 380, 0.5f, 0.004f, 4f);
            AddChirp(b, 0.12, 0.22, 380, 95, 0.55f, 0.004f, 3f);
            // 泡泡破裂
            for (int k = 0; k < 2; k++)
            {
                int pn = (int)(0.03 * SR);
                var pop = White(pn);
                Filter(pop, FilterType.Bandpass, 1200 + k * 700, 2.0f);
                for (int i = 0; i < pn; i++) pop[i] *= (float)Math.Exp(-i / (0.004 * SR));
                AddAt(b, pop, 0.27 + k * 0.07, 0.4f);
            }
        }

        // 卡通弹性 wobble
        int wn = (int)(0.22 * SR);
        var wob = new float[wn];
        double ph = 0;
        for (int i = 0; i < wn; i++)
        {
            double t = (double)i / SR;
            double f = (variant == 0 ? 420 : 260) * (1 + 0.06 * Math.Sin(2 * Math.PI * 17 * t));
            ph += 2 * Math.PI * f / SR;
            wob[i] = (float)(Math.Sin(ph) * Math.Exp(-t * 10) * 0.18);
        }
        AddAt(b, wob, 0.06, 0.5f);

        SoftClip(b, 1.05f);
        return b;
    }

    static float[] MilkLaugh()
    {
        rng = new System.Random(6700);
        int n = (int)(0.85 * SR);
        var b = new float[n];

        for (int k = 0; k < 4; k++)
        {
            float f0 = 470 + k * 55;
            var giggle = Voice(0.085, f0, f0 * 1.18f, 900, 1950, 0.12f, 0.10f, 8f, 0, 0, 0.8f);
            AddAt(b, giggle, 0.03 + k * 0.16, 0.55f - k * 0.07f);
        }

        // 呼吸/笑声尾巴
        int bn = (int)(0.30 * SR);
        var breath = White(bn);
        Filter(breath, FilterType.Bandpass, 1800, 0.8f);
        for (int i = 0; i < bn; i++) breath[i] *= (float)(Math.Exp(-i / (0.07 * SR)) * 0.15);
        AddAt(b, breath, 0.68, 0.4f);

        SoftClip(b, 1.05f);
        return b;
    }

    static float[] MilkDeath()
    {
        rng = new System.Random(6800);
        int n = (int)(1.45 * SR);
        var b = new float[n];

        var wah = Voice(0.95, 640, 170, 850, 1900, 0.15f, 0.10f, 2.2f, 9f, 0.05f, 1.4f);
        for (int i = 0; i < wah.Length; i++)
        {
            double t = (double)i / SR;
            double e = Smooth(Math.Min(1, t / 0.02)) * Smooth(Math.Min(1, (0.95 - t) / 0.2));
            wah[i] *= (float)(e * (0.8 + 0.2 * Math.Sin(2 * Math.PI * 9 * t)));
        }
        AddAt(b, wah, 0.02, 0.75f);

        // 漏气
        int ln = (int)(0.85 * SR);
        var leak = White(ln);
        Filter(leak, FilterType.Bandpass, 3000, 0.7f);
        for (int i = 0; i < ln; i++)
        {
            double t = (double)i / SR;
            leak[i] *= (float)(Math.Exp(-t * 4.5) * 0.5);
        }
        AddAt(b, leak, 0.45, 0.3f);

        var pop = Thump(0.09, 300, 80, 40, 0.5f);
        AddAt(b, pop, 1.30, 0.4f);

        SoftClip(b, 1.1f);
        return b;
    }

    static float[] DogePunch(int variant)
    {
        rng = new System.Random(7700 + variant);
        double dur = variant == 0 ? 0.40 : 0.54;
        int n = (int)(dur * SR);
        var b = new float[n];
        float hit = variant == 0 ? 0.085f : 0.12f;

        // 拳风
        var air = White((int)(hit * SR + 0.02 * SR));
        var bp = BandSweep(air, 1900, 420, 0.8f, 0.6f);
        for (int i = 0; i < bp.Length; i++)
        {
            double t = (double)i / SR;
            bp[i] *= (float)(Math.Pow(Math.Min(1, t / hit), 2.0) * 0.5);
        }
        AddAt(b, bp, 0, 0.5f);

        // 落点
        var th = Thump(0.30, 78, 36, 12, 1.2f);
        AddAt(b, th, hit, 1.0f);

        // 中频冲击
        var crack = White((int)(0.05 * SR));
        Filter(crack, FilterType.Bandpass, 1400, 1.1f);
        for (int i = 0; i < crack.Length; i++) crack[i] *= (float)Math.Exp(-i / (0.008 * SR));
        AddAt(b, crack, hit, 0.55f);

        // 闷哼
        var grunt = Voice(0.16, 150, 95, 460, 900, 0.35f, 0.2f, 7f, 18f, 0.02f, 1f);
        AddAt(b, grunt, hit - 0.02, 0.35f);

        if (variant == 1)
        {
            var sub = Thump(0.4, 55, 32, 9, 0.8f);
            AddAt(b, sub, hit, 0.7f);
        }

        SoftClip(b, 1.5f);
        return b;
    }

    static float[] DogeBark()
    {
        rng = new System.Random(7800);
        int n = (int)(0.6 * SR);
        var b = new float[n];

        for (int k = 0; k < 2; k++)
        {
            var bark = Voice(0.14, 340 - k * 25, 175 - k * 15, 780, 1750, 0.42f, 0.22f, 9f, 0, 0, 1.1f);
            AddAt(b, bark, 0.02 + k * 0.21, 0.85f);

            var breath = White((int)(0.07 * SR));
            Filter(breath, FilterType.Bandpass, 2600, 0.8f);
            for (int i = 0; i < breath.Length; i++) breath[i] *= (float)Math.Exp(-i / (0.015 * SR));
            AddAt(b, breath, 0.02 + k * 0.21, 0.35f);
        }

        SoftClip(b, 1.6f);
        return b;
    }

    static float[] DogeDeath()
    {
        rng = new System.Random(7900);
        int n = (int)(1.6 * SR);
        var b = new float[n];

        var oof = Voice(0.95, 360, 82, 520, 1150, 0.32f, 0.18f, 1.8f, 6f, 0.05f, 1.5f);
        for (int i = 0; i < oof.Length; i++)
        {
            double t = (double)i / SR;
            double e = Smooth(Math.Min(1, t / 0.02)) * Smooth(Math.Min(1, (0.95 - t) / 0.3));
            oof[i] *= (float)(e * (0.8 + 0.2 * Math.Sin(2 * Math.PI * 7 * t)));
        }
        AddAt(b, oof, 0.02, 0.85f);

        // 倒地
        var th = Thump(0.5, 80, 34, 9, 1.2f);
        AddAt(b, th, 0.62, 1.0f);
        var dust = White((int)(0.4 * SR));
        Filter(dust, FilterType.Lowpass, 600, 0.7f);
        for (int i = 0; i < dust.Length; i++) dust[i] *= (float)Math.Exp(-i / (0.09 * SR));
        AddAt(b, dust, 0.62, 0.35f);

        // 尾巴的 wow
        var wow = Voice(0.5, 260, 130, 650, 1400, 0.30f, 0.15f, 2.0f, 7f, 0.04f, 1.2f);
        AddAt(b, wow, 1.05, 0.4f);

        SoftClip(b, 1.5f);
        return b;
    }

    // =====================================================================
    //  基础合成
    // =====================================================================

    static float Smooth(double x)
    {
        x = x < 0 ? 0 : x > 1 ? 1 : x;
        return (float)(x * x * (3 - 2 * x));
    }

    static float[] White(int n)
    {
        var b = new float[n];
        for (int i = 0; i < n; i++) b[i] = (float)(rng.NextDouble() * 2 - 1);
        return b;
    }

    static float[] Pink(int n)
    {
        var b = new float[n];
        double b0 = 0, b1 = 0, b2 = 0, b3 = 0, b4 = 0, b5 = 0, b6 = 0;
        for (int i = 0; i < n; i++)
        {
            double w = rng.NextDouble() * 2 - 1;
            b0 = 0.99886 * b0 + w * 0.0555179;
            b1 = 0.99332 * b1 + w * 0.0750759;
            b2 = 0.96900 * b2 + w * 0.1538520;
            b3 = 0.86650 * b3 + w * 0.3104856;
            b4 = 0.55000 * b4 + w * 0.5329522;
            b5 = -0.7616 * b5 - w * 0.0168980;
            double o = b0 + b1 + b2 + b3 + b4 + b5 + b6 + w * 0.5362;
            b6 = w * 0.115926;
            b[i] = (float)(o * 0.11);
        }
        return b;
    }

    static void AddAt(float[] dst, float[] src, double at, float gain)
    {
        int off = (int)(at * SR);
        for (int i = 0; i < src.Length; i++)
        {
            int j = off + i;
            if (j >= 0 && j < dst.Length) dst[j] += src[i] * gain;
        }
    }

    static void Filter(float[] x, FilterType type, float freq, float q, float gainDb = 0f)
    {
        double w0 = 2 * Math.PI * freq / SR;
        double cs = Math.Cos(w0), sn = Math.Sin(w0);
        double alpha = sn / (2 * q);
        double A = Math.Pow(10, gainDb / 40.0);
        double b0, b1, b2, a0, a1, a2;

        switch (type)
        {
            case FilterType.Lowpass:
                b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = (1 - cs) / 2;
                a0 = 1 + alpha; a1 = -2 * cs; a2 = 1 - alpha;
                break;
            case FilterType.Highpass:
                b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = (1 + cs) / 2;
                a0 = 1 + alpha; a1 = -2 * cs; a2 = 1 - alpha;
                break;
            case FilterType.Bandpass:
                b0 = alpha; b1 = 0; b2 = -alpha;
                a0 = 1 + alpha; a1 = -2 * cs; a2 = 1 - alpha;
                break;
            default: // Peak
                b0 = 1 + alpha * A; b1 = -2 * cs; b2 = 1 - alpha * A;
                a0 = 1 + alpha / A; a1 = -2 * cs; a2 = 1 - alpha / A;
                break;
        }

        b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
        double z1 = 0, z2 = 0;
        for (int i = 0; i < x.Length; i++)
        {
            double inp = x[i];
            double y = b0 * inp + z1;
            z1 = b1 * inp - a1 * y + z2;
            z2 = b2 * inp - a2 * y;
            x[i] = (float)y;
        }
    }

    /// <summary>时间变化带通（TPT SVF），f0→f1，curve>1 前段停留更久。</summary>
    static float[] BandSweep(float[] x, float f0, float f1, float q, float curve)
    {
        int n = x.Length;
        var outp = new float[n];
        double ic1 = 0, ic2 = 0;
        double k = 1.0 / q;
        for (int i = 0; i < n; i++)
        {
            double u = n > 1 ? (double)i / (n - 1) : 0;
            double f = f0 + (f1 - f0) * Math.Pow(u, curve);
            if (f < 20) f = 20;
            if (f > SR * 0.45) f = SR * 0.45;
            double g = Math.Tan(Math.PI * f / SR);
            double a1 = 1.0 / (1.0 + g * (g + k));
            double a2 = g * a1;
            double a3 = g * a2;
            double v3 = x[i] - ic2;
            double v1 = a1 * ic1 + a2 * v3;
            double v2 = ic2 + a2 * ic1 + a3 * v3;
            ic1 = 2 * v1 - ic1;
            ic2 = 2 * v2 - ic2;
            outp[i] = (float)v1;
        }
        return outp;
    }

    static float[] Thump(double dur, float f0, float f1, float decay, float amp)
    {
        int n = (int)(dur * SR);
        var b = new float[n];
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            double f = f1 + (f0 - f1) * Math.Exp(-t * 18);
            ph += 2 * Math.PI * f / SR;
            double e = Math.Exp(-t * decay) * (1 - Math.Exp(-t * 900));
            b[i] = (float)(Math.Sin(ph) * e * amp);
        }
        return b;
    }

    static float[] Metal(double dur, float[] freqs, float amp, float decay, int seed)
    {
        int n = (int)(dur * SR);
        var b = new float[n];
        var r = new System.Random(seed);
        for (int pi = 0; pi < freqs.Length; pi++)
        {
            double f = freqs[pi] * (1 + (r.NextDouble() - 0.5) * 0.006);
            double d = decay * (0.85 + r.NextDouble() * 0.3);
            double ph = r.NextDouble() * Math.PI * 2;
            double a = amp / (1 + pi * 0.35);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                double glide = 1 - 0.012 * Math.Min(1, t / dur);
                ph += 2 * Math.PI * f * glide / SR;
                b[i] += (float)(Math.Sin(ph) * a * Math.Exp(-t * d));
            }
        }
        return b;
    }

    static void AddChirp(float[] dst, double at, double dur, float f0, float f1, float amp, float attack, float decay)
    {
        int off = (int)(at * SR);
        int n = (int)(dur * SR);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            int j = off + i;
            if (j < 0 || j >= dst.Length) continue;
            double t = (double)i / SR;
            double u = n > 1 ? (double)i / (n - 1) : 0;
            double f = f0 + (f1 - f0) * u;
            ph += 2 * Math.PI * f / SR;
            double e = Smooth(Math.Min(1, t / Math.Max(0.0005, attack))) * Math.Exp(-t * decay);
            e *= Smooth(Math.Min(1, (dur - t) / 0.012));
            dst[j] += (float)(Math.Sin(ph) * e * amp);
        }
    }

    static float[] Voice(double dur, float f0, float f1, float form1, float form2,
                         float rough, float breath, float decay, float vibHz, float vibDepth, float curve)
    {
        int n = (int)(dur * SR);
        var src = new float[n];
        var br = White(n);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            double u = n > 1 ? (double)i / (n - 1) : 0;
            double f = f1 + (f0 - f1) * Math.Pow(1 - u, curve);
            if (vibHz > 0) f *= 1 + vibDepth * Math.Sin(2 * Math.PI * vibHz * t);
            ph += f / SR;
            double saw = 2 * (ph - Math.Floor(ph)) - 1;
            src[i] = (float)(saw * 0.85 + (rng.NextDouble() * 2 - 1) * rough);
        }

        var fl = (float[])src.Clone(); Filter(fl, FilterType.Bandpass, form1, 3.2f);
        var fh = (float[])src.Clone(); Filter(fh, FilterType.Bandpass, form2, 4.5f);
        var low = (float[])src.Clone(); Filter(low, FilterType.Lowpass, 420, 0.8f);

        var b = new float[n];
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            double e = Smooth(Math.Min(1, t / 0.008)) * Smooth(Math.Min(1, (dur - t) / Math.Min(0.12, dur * 0.25))) * Math.Exp(-t * decay);
            double brg = br[i] * breath;
            b[i] = (float)((fl[i] * 1.0 + fh[i] * 0.55 + low[i] * 0.55 + brg) * e);
        }
        return b;
    }

    static void SoftClip(float[] b, float drive)
    {
        float norm = (float)Math.Tanh(drive);
        for (int i = 0; i < b.Length; i++)
            b[i] = (float)Math.Tanh(b[i] * drive) / norm;
    }

    static void Normalize(float[] b, float peak)
    {
        float m = 0;
        for (int i = 0; i < b.Length; i++) { float a = Math.Abs(b[i]); if (a > m) m = a; }
        if (m < 1e-9f) return;
        float g = peak / m;
        for (int i = 0; i < b.Length; i++) b[i] *= g;
    }

    static void Fade(float[] b, double inSec, double outSec)
    {
        int ni = (int)(inSec * SR);
        int no = (int)(outSec * SR);
        for (int i = 0; i < ni && i < b.Length; i++) b[i] *= Smooth((float)i / Math.Max(1, ni));
        for (int i = 0; i < no && i < b.Length; i++)
            b[b.Length - 1 - i] *= Smooth((float)i / Math.Max(1, no));
    }

    static void Master(float[] b, float peakTarget)
    {
        Filter(b, FilterType.Highpass, 30, 0.7f);
        SoftClip(b, 1.15f);
        Fade(b, 0.003, 0.03);
        Normalize(b, peakTarget);

        // 统一感知响度：密集噪声/长音不让 RMS 冲太高
        float rms = RmsOf(b);
        if (rms > 0.27f)
        {
            float g = 0.27f / rms;
            for (int i = 0; i < b.Length; i++) b[i] *= g;
        }
    }

    static float PeakOf(float[] b)
    {
        float m = 0;
        for (int i = 0; i < b.Length; i++) { float a = Math.Abs(b[i]); if (a > m) m = a; }
        return m;
    }

    static float RmsOf(float[] b)
    {
        double s = 0;
        for (int i = 0; i < b.Length; i++) s += (double)b[i] * b[i];
        return (float)Math.Sqrt(s / Math.Max(1, b.Length));
    }

    /// <summary>8 个倍频程带通能量加权，估算频谱重心。</summary>
    static float CentroidOf(float[] b)
    {
        float[] centers = { 120, 240, 480, 960, 1920, 3840, 7680, 12000 };
        double sumE = 0, sumW = 0;
        for (int k = 0; k < centers.Length; k++)
        {
            var c = (float[])b.Clone();
            Filter(c, FilterType.Bandpass, centers[k], 1.2f);
            double e = 0;
            for (int i = 0; i < c.Length; i++) e += (double)c[i] * c[i];
            sumE += e;
            sumW += e * centers[k];
        }
        return sumE > 1e-12 ? (float)(sumW / sumE) : 0;
    }

    // =====================================================================
    //  输出
    // =====================================================================

    static void WriteWav(string path, float[] data)
    {
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            int n = data.Length;
            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + n * 2);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(SR);
            bw.Write(SR * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(n * 2);
            for (int i = 0; i < n; i++)
            {
                float v = data[i];
                if (v > 0.999f) v = 0.999f;
                if (v < -0.999f) v = -0.999f;
                bw.Write((short)Math.Round(v * 32767f));
            }
        }
    }

    static void ApplyImportSettings(List<Entry> entries)
    {
        foreach (var e in entries)
        {
            AssetDatabase.ImportAsset(e.RelPath, ImportAssetOptions.ForceUpdate);
            var imp = AssetImporter.GetAtPath(e.RelPath) as AudioImporter;
            if (imp == null) continue;
            imp.forceToMono = true;
            imp.loadInBackground = false;
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.PCM;
            s.preloadAudioData = true;
            imp.defaultSampleSettings = s;
            imp.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    static void WriteReadme(string root, List<Entry> entries)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# 角色 / 怪物音效包（CharacterSFX）");
        sb.AppendLine();
        sb.AppendLine("> 原创程序化合成，无第三方采样，可随项目商用。48 kHz / 16-bit / 单声道。");
        sb.AppendLine();
        sb.AppendLine("## 角色与游戏素材对照");
        sb.AppendLine();
        sb.AppendLine("| # | 角色 | 项目内素材 / Prefab | 声音性格 |");
        sb.AppendLine("|---|------|--------------------|----------|");
        sb.AppendLine("| 1 | 耄耋 | `耄耋素材.png` / 玩家 | 暴躁橘猫：爪击干脆、哈气有颗粒和压迫感 |");
        sb.AppendLine("| 2 | 我的刀盾 | `我的刀盾2.png` / Enemy 1 - FrogSwordAndShield | 憨、肉、湿，拍击像海豹翻身 |");
        sb.AppendLine("| 3 | 大狗嚼 | `大狗嚼.png` / Enemy 6 - HugeDoge（BOSS） | 巨口、低频、咬合带牙与肉 |");
        sb.AppendLine("| 4 | 刀盾 | `刀盾 (2).png` / Enemy 2 - SwordAndShield | 金属刀鸣 + 木盾，精英感 |");
        sb.AppendLine("| 5 | 奶龙 | `奶龙.png` / Enemy 4 - MilkDragon | 卡通 boing、咯咯笑、泄气死亡 |");
        sb.AppendLine("| 6 | doge | `第2版doge.png` / Enemy 5 - MuscleDoge | 肌肉柴犬：重拳、低沉吠、oof 死亡 |");
        sb.AppendLine();
        sb.AppendLine("## 文件清单");
        sb.AppendLine();
        sb.AppendLine("| 文件 | 用途 | 时长 |");
        sb.AppendLine("|------|------|-----:|");
        foreach (var e in entries)
        {
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "| `{0}` | {1} · {2} | {3:0.00}s |",
                e.RelPath.Substring("Assets/Audio/CharacterSFX/".Length), e.Character, e.Title, e.Data.Length / (float)SR));
        }
        sb.AppendLine();
        sb.AppendLine("## 接入建议（Unity）");
        sb.AppendLine();
        sb.AppendLine("1. 全部已设为 **Force To Mono / Decompress On Load / PCM / Preload**，适配 2D 与移动端短音效。");
        sb.AppendLine("2. 攻击音效随机取 1~3 个变体，并对 `AudioSource.pitch` 做 `Random.Range(0.94f, 1.06f)`，避免机械重复。");
        sb.AppendLine("3. 耄耋哈气：短警告用于起手，长持续用于蓄力，红温爆发用于低血/怒气满；三者共用一条 AudioSource 并做 `Stop()` 抢占。");
        sb.AppendLine("4. 死亡音效建议在 `EnemyController` 死亡分支播放，并把对象销毁延后到音效时长（或挂独立 AudioSource 到场景）。");
        sb.AppendLine("5. BOSS 咆哮/死亡可走独立 AudioSource，音量比杂兵高 2~4 dB，并加极轻的低通（约 12 kHz）贴合移动端小喇叭。");
        sb.AppendLine();
        sb.AppendLine("## 重新生成 / 调参");
        sb.AppendLine();
        sb.AppendLine("运行 Unity 菜单 **Tools → Audio → Generate Character SFX**，会覆盖本目录并重建试听页。");
        sb.AppendLine("生成器：`Assets/Editor/CharacterSfxGenerator.cs`。每个角色的音色参数都在对应函数里，改参数即可重生成。");
        sb.AppendLine();
        sb.AppendLine("## 版权");
        sb.AppendLine();
        sb.AppendLine("全部由振荡器 / 噪声 / 滤波器实时合成，不含任何现成录音采样，无第三方授权负担。");
        File.WriteAllText(Path.Combine(root, "README.md"), sb.ToString(), new UTF8Encoding(false));
    }

    static string WritePreview(string root, List<Entry> entries)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html><html lang=\"zh-CN\"><head><meta charset=\"utf-8\">");
        sb.AppendLine("<title>耄耋幸存者 · 角色音效试听</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body{background:#14100c;color:#f2e6d8;font-family:system-ui,'Microsoft YaHei',sans-serif;margin:0;padding:32px;}");
        sb.AppendLine("h1{font-size:26px;margin:0 0 6px;color:#ffb347}.sub{color:#9b8b7a;margin-bottom:26px;font-size:13px}");
        sb.AppendLine(".char{margin:0 0 26px;border:1px solid #3a2f24;border-radius:12px;background:#1c1712;overflow:hidden}");
        sb.AppendLine(".char h2{font-size:17px;margin:0;padding:14px 18px;background:#241d16;color:#ffcf8a;border-bottom:1px solid #3a2f24}");
        sb.AppendLine(".row{display:flex;align-items:center;gap:14px;padding:10px 18px;border-bottom:1px solid #2a231b}");
        sb.AppendLine(".row:last-child{border-bottom:none}.meta{flex:1;min-width:0}.t{font-size:14px}.d{font-size:12px;color:#9b8b7a;margin-top:3px}");
        sb.AppendLine("audio{width:280px;height:34px;filter:sepia(.35) saturate(1.1)}");
        sb.AppendLine(".tag{font-size:11px;color:#6f6152;white-space:nowrap}");
        sb.AppendLine("</style></head><body><h1>耄耋幸存者 · 角色音效试听</h1>");
        sb.AppendLine("<div class=\"sub\">原创程序化合成 · 48 kHz / mono · 共 " + entries.Count + " 条 · 直接用浏览器试听</div>");

        string last = "";
        foreach (var e in entries)
        {
            if (e.Character != last)
            {
                if (last != "") sb.AppendLine("</div>");
                sb.AppendLine("<div class=\"char\"><h2>" + e.Character + "</h2>");
                last = e.Character;
            }
            sb.AppendLine("<div class=\"row\"><div class=\"meta\"><div class=\"t\">" + e.Title + "</div><div class=\"d\">" + e.Desc + "</div></div>");
            sb.AppendLine("<div class=\"tag\">" + (e.Data.Length / (float)SR).ToString("0.00", CultureInfo.InvariantCulture) + "s</div>");
            sb.AppendLine("<audio controls preload=\"none\" src=\"" + e.RelPath.Replace("\\", "/") + "\"></audio></div>");
        }
        if (last != "") sb.AppendLine("</div>");
        sb.AppendLine("</body></html>");

        string outPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "CharacterSFX_Preview.html");
        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
        return outPath;
    }

    static string RenderWaveformSheet(List<Entry> entries)
    {
        int tw = 720, th = 74, gap = 6;
        int h = entries.Count * (th + gap) + gap;
        var tex = new Texture2D(tw, h, TextureFormat.RGBA32, false);
        var px = new Color32[tw * h];
        var bg = new Color32(18, 14, 10, 255);
        var line = new Color32(58, 47, 36, 255);
        for (int i = 0; i < px.Length; i++) px[i] = bg;

        Color32[] palette =
        {
            new Color32(255, 165, 60, 255),
            new Color32(210, 180, 120, 255),
            new Color32(255, 110, 80, 255),
            new Color32(150, 200, 255, 255),
            new Color32(255, 225, 90, 255),
            new Color32(180, 230, 150, 255)
        };

        for (int idx = 0; idx < entries.Count; idx++)
        {
            var e = entries[idx];
            int top = h - (idx + 1) * (th + gap);
            int mid = top + th / 2;

            for (int x = 0; x < tw; x++) px[(mid) * tw + x] = line;

            var data = e.Data;
            int per = Math.Max(1, data.Length / tw);
            for (int x = 0; x < tw; x++)
            {
                int s0 = x * per;
                int s1 = Math.Min(data.Length, s0 + per);
                float mn = 0, mx = 0;
                for (int s = s0; s < s1; s++)
                {
                    if (data[s] < mn) mn = data[s];
                    if (data[s] > mx) mx = data[s];
                }
                int y0 = mid - (int)(mx * (th / 2 - 4));
                int y1 = mid - (int)(mn * (th / 2 - 4));
                if (y0 == y1) y1 = y0 + 1;
                for (int y = Math.Min(y0, y1); y <= Math.Max(y0, y1); y++)
                {
                    if (y < 0 || y >= h) continue;
                    px[y * tw + x] = palette[Math.Min(palette.Length - 1, idx / 5)];
                }
            }
        }

        tex.SetPixels32(px);
        tex.Apply();
        string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Temp", "CharacterSfx_Waveforms.png");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
        return path;
    }
}
