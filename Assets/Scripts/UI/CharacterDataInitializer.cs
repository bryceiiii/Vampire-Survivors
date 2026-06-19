#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
#endif

/// <summary>
/// 编辑器工具：一键创建默认角色数据资产
/// 在Unity菜单: Tools → Create Default Character Data
/// </summary>
public static class CharacterDataInitializer
{
#if UNITY_EDITOR
    [MenuItem("Tools/Create Default Character Data")]
    public static void CreateDefaultCharacters()
    {
        string path = "Assets/ScriptableObjects/Characters";
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Characters");

        CreateCharacter("橘猫", 100, 10, 5f, 1.5f, 3, 0, true, path);
        CreateCharacter("黑猫", 120, 12, 5.2f, 1.6f, 3, 500, false, path);
        CreateCharacter("柴犬", 150, 15, 5.5f, 1.8f, 3, 1000, false, path);
        CreateCharacter("狐狸", 130, 18, 6f, 2f, 3, 1500, false, path);
        CreateCharacter("熊猫", 200, 20, 4.5f, 2.2f, 4, 2000, false, path);
        CreateCharacter("老虎", 180, 25, 5.8f, 1.9f, 3, 3000, false, path);

        AssetDatabase.Refresh();
        Debug.Log("✅ 已创建6个默认角色数据资产到 " + path);
    }

    private static void CreateCharacter(string name, int hp, int atk, float speed, float pickup, int weapons, int price, bool defaultUnlocked, string folder)
    {
        CharacterData data = ScriptableObject.CreateInstance<CharacterData>();
        data.characterName = name;
        data.baseHP = hp;
        data.baseAttack = atk;
        data.baseMoveSpeed = speed;
        data.basePickupRange = pickup;
        data.baseMaxWeapons = weapons;
        data.unlockPrice = price;
        data.isDefaultUnlocked = defaultUnlocked;

        string assetPath = $"{folder}/{name}.asset";
        AssetDatabase.CreateAsset(data, assetPath);
    }
#endif
}
