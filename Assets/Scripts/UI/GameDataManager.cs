using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏数据管理器 - 跨场景持久化管理金币和角色解锁状态
/// 挂载到场景中的空GameObject上，设置DontDestroyOnLoad
/// </summary>
public class GameDataManager : MonoBehaviour
{
    public static GameDataManager instance;

    [Header("所有角色数据")]
    public List<CharacterData> allCharacters = new List<CharacterData>();

    [Header("当前数据")]
    public int totalCoins = 1000;                  // 总金币数
    public int selectedCharacterIndex = 0;         // 当前选中的角色索引
    public List<int> unlockedCharacterIds = new List<int>(); // 已解锁角色ID列表

    // PlayerPrefs Key
    private const string COINS_KEY = "TotalCoins";
    private const string UNLOCKED_CHARS_KEY = "UnlockedCharacters";
    private const string SELECTED_CHAR_KEY = "SelectedCharacter";

    private void Awake()
    {
        // 单例 + 跨场景保持
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadGameData();
    }

    /// <summary>
    /// 从 PlayerPrefs 加载数据（每次启动自动同步 isDefaultUnlocked 标志）
    /// </summary>
    private void LoadGameData()
    {
        totalCoins = PlayerPrefs.GetInt(COINS_KEY, 1000);
        selectedCharacterIndex = PlayerPrefs.GetInt(SELECTED_CHAR_KEY, 0);

        unlockedCharacterIds = new List<int>();
        string unlockedStr = PlayerPrefs.GetString(UNLOCKED_CHARS_KEY, "");
        if (!string.IsNullOrEmpty(unlockedStr))
        {
            // 从存档加载已解锁
            string[] ids = unlockedStr.Split(',');
            foreach (string id in ids)
            {
                if (int.TryParse(id, out int parsedId))
                    unlockedCharacterIds.Add(parsedId);
            }
        }

        // 始终同步：确保勾了 isDefaultUnlocked 的角色一定在解锁列表里
        bool changed = false;
        for (int i = 0; i < allCharacters.Count; i++)
        {
            if (allCharacters[i].isDefaultUnlocked && !unlockedCharacterIds.Contains(i))
            {
                unlockedCharacterIds.Add(i);
                changed = true;
            }
        }

        if (changed)
            SaveGameData();
    }

    /// <summary>
    /// 保存数据到 PlayerPrefs
    /// </summary>
    public void SaveGameData()
    {
        PlayerPrefs.SetInt(COINS_KEY, totalCoins);
        PlayerPrefs.SetInt(SELECTED_CHAR_KEY, selectedCharacterIndex);
        PlayerPrefs.SetString(UNLOCKED_CHARS_KEY, string.Join(",", unlockedCharacterIds));
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 检查角色是否已解锁
    /// </summary>
    public bool IsCharacterUnlocked(int index)
    {
        return unlockedCharacterIds.Contains(index);
    }

    /// <summary>
    /// 购买角色
    /// </summary>
    public bool PurchaseCharacter(int index)
    {
        if (index < 0 || index >= allCharacters.Count)
            return false;

        if (IsCharacterUnlocked(index))
            return true; // 已经拥有

        int price = allCharacters[index].unlockPrice;
        if (totalCoins >= price)
        {
            totalCoins -= price;
            unlockedCharacterIds.Add(index);
            SaveGameData();
            return true;
        }
        return false;
    }

    /// <summary>
    /// 增加金币
    /// </summary>
    public void AddCoins(int amount)
    {
        totalCoins += amount;
        SaveGameData();
    }

    /// <summary>
    /// 获取当前选中的角色数据
    /// </summary>
    public CharacterData GetSelectedCharacter()
    {
        if (selectedCharacterIndex >= 0 && selectedCharacterIndex < allCharacters.Count)
            return allCharacters[selectedCharacterIndex];
        return allCharacters.Count > 0 ? allCharacters[0] : null;
    }

    /// <summary>
    /// 重置所有数据（调试用）
    /// </summary>
    [ContextMenu("重置所有数据（金币+解锁）")]
    public void ResetData()
    {
        totalCoins = 1000;
        selectedCharacterIndex = 0;
        unlockedCharacterIds = new List<int>();
        for (int i = 0; i < allCharacters.Count; i++)
        {
            if (allCharacters[i].isDefaultUnlocked)
                unlockedCharacterIds.Add(i);
        }
        SaveGameData();
        Debug.Log("[GameDataManager] 所有数据已重置。");
    }

    /// <summary>
    /// 锁定指定角色（移出解锁列表）
    /// </summary>
    [ContextMenu("锁定当前选中角色")]
    public void LockSelectedCharacter()
    {
        LockCharacter(selectedCharacterIndex);
        Debug.Log($"[GameDataManager] 已锁定当前角色（索引 {selectedCharacterIndex}）。");
    }

    /// <summary>
    /// 锁定指定角色（移出解锁列表）
    /// </summary>
    public void LockCharacter(int index)
    {
        if (index < 0 || index >= allCharacters.Count) return;
        // 默认解锁的角色不允许锁定
        if (allCharacters[index].isDefaultUnlocked) return;
        
        unlockedCharacterIds.Remove(index);
        // 如果当前选中了这个角色，切回默认角色
        if (selectedCharacterIndex == index)
            selectedCharacterIndex = 0;
        SaveGameData();
    }

    /// <summary>
    /// 重置全部解锁状态（只保留默认角色）
    /// </summary>
    [ContextMenu("重置解锁状态（只保留默认角色）")]
    public void ResetAllUnlocks()
    {
        unlockedCharacterIds = new List<int>();
        for (int i = 0; i < allCharacters.Count; i++)
        {
            if (allCharacters[i].isDefaultUnlocked)
                unlockedCharacterIds.Add(i);
        }
        SaveGameData();
        Debug.Log("[GameDataManager] 解锁状态已重置，只保留默认角色。");
    }
}
