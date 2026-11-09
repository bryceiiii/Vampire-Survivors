using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敌人音效类型。用于把 prefab 和 CharacterSfxPlayer 里的音频对上。
/// 新增敌人时在这里加一个枚举值，再在 prefab 上挂 EnemySfxProfile 选好类型即可。
/// </summary>
public enum EnemySfxKind
{
    None = 0,
    MySwordShield = 1, // 我的刀盾 / Enemy 1 - FrogSwordAndShield
    SwordShield = 2,   // 刀盾 / Enemy 2 - SwordAndShield
    BigDogChew = 3,    // 大狗嚼 / Enemy 6 - HugeDoge
    MilkDragon = 4,    // 奶龙 / Enemy 4 - MilkDragon（暂为占位）
    Doge = 5,          // doge / Enemy 5 - MuscleDoge（暂为占位）
    BlueSlime = 6      // 蓝史莱姆，暂无专属音效
}

/// <summary>
/// 角色音效总播放器。挂在 Main 场景的 SFX Manager 上。
/// 自带 8 条 2D AudioSource 轮换，不占用 SFXManager 原来的 11 条索引音源。
/// </summary>
public class CharacterSfxPlayer : MonoBehaviour
{
    public static CharacterSfxPlayer instance;

    [Header("耄耋")]
    public AudioClip maodieClaw;
    public AudioClip maodieHiss;

    [Header("我的刀盾")]
    public AudioClip mySwordShieldAttack;
    public AudioClip mySwordShieldDeath;

    [Header("刀盾")]
    public AudioClip swordShieldAttack;
    public AudioClip swordShieldDeath;

    [Header("大狗嚼")]
    public AudioClip bigDogChewAttack;
    public AudioClip bigDogChewDeath;

    [Header("奶龙（占位）")]
    public AudioClip milkDragonAttack;
    public AudioClip milkDragonDeath;

    [Header("doge（占位）")]
    public AudioClip dogeAttack;
    public AudioClip dogeDeath;

    [Header("Mix")]
    [Range(0f, 1f)] public float volume = 0.9f;

    private AudioSource[] pool;
    private int cursor;

    /// <summary>最近播放过的 clip 名称，调试/验收用，最多保留 32 条。</summary>
    public readonly List<string> playHistory = new List<string>();

    void Awake()
    {
        instance = this;
        pool = new AudioSource[8];
        for (int i = 0; i < pool.Length; i++)
        {
            var go = new GameObject("CharacterSfxSource_" + i);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f; // 2D 音效，手机竖屏不需要空间衰减
            src.loop = false;
            pool[i] = src;
        }
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public void PlayClip(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {
        if (clip == null || pool == null) return;
        var src = pool[cursor];
        cursor = (cursor + 1) % pool.Length;
        src.pitch = pitch;
        src.clip = clip; // 仅用于 Inspector 调试时能看出最近播放的是哪条素材
        src.PlayOneShot(clip, Mathf.Clamp01(volume * volumeScale));
        playHistory.Add(clip.name);
        if (playHistory.Count > 32) playHistory.RemoveAt(0);
    }

    public void PlayClaw()
    {
        // 轻微随机音高，避免连续爪击像复读机
        PlayClip(maodieClaw, 1f, Random.Range(0.97f, 1.03f));
    }

    public void PlayHiss()
    {
        PlayClip(maodieHiss, 0.95f);
    }

    public void PlayEnemyAttack(EnemySfxKind kind)
    {
        switch (kind)
        {
            case EnemySfxKind.MySwordShield:
                PlayClip(mySwordShieldAttack, 1f, Random.Range(0.98f, 1.02f));
                break;
            case EnemySfxKind.SwordShield:
                PlayClip(swordShieldAttack, 1f, Random.Range(0.98f, 1.02f));
                break;
            case EnemySfxKind.BigDogChew:
                PlayClip(bigDogChewAttack, 1f, Random.Range(0.96f, 1.02f));
                break;
            case EnemySfxKind.MilkDragon:
                PlayClip(milkDragonAttack, 0.9f);
                break;
            case EnemySfxKind.Doge:
                PlayClip(dogeAttack, 0.9f);
                break;
            default:
                break; // BlueSlime 暂无专属音效
        }
    }

    public AudioClip GetEnemyDeathClip(EnemySfxKind kind)
    {
        switch (kind)
        {
            case EnemySfxKind.MySwordShield: return mySwordShieldDeath;
            case EnemySfxKind.SwordShield: return swordShieldDeath;
            case EnemySfxKind.BigDogChew: return bigDogChewDeath;
            case EnemySfxKind.MilkDragon: return milkDragonDeath;
            case EnemySfxKind.Doge: return dogeDeath;
            default: return null;
        }
    }

    public void PlayEnemyDeath(EnemySfxKind kind)
    {
        AudioClip clip = GetEnemyDeathClip(kind);
        if (clip != null) PlayClip(clip, 0.95f);
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // 哈气技能还没做，先给一个编辑器/开发包内的试听键，方便验收素材。
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H)) PlayHiss();
    }
#endif
}
