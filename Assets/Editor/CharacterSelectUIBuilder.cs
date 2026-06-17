#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 一键生成角色选择UI的Editor工具
/// 使用方法: Unity菜单 → Tools → Build Character Select UI
/// 自动创建: Canvas层级、角色卡片预制体、商店物品预制体、点指示器预制体、GameDataManager
/// 自动挂载所有组件引用
/// </summary>
public class CharacterSelectUIBuilder : EditorWindow
{
    // ========== 生成选项 ==========
    private bool buildInCurrentScene = true;
    private bool createCharacterDataAssets = true;
    private bool createNewScene = false;
    private string newSceneName = "CharacterSelect";
    private bool addToBuildSettings = true;

    // ========== 颜色常量（绿色草地风格）==========
    private static readonly Color DarkGreenBg = new Color(0.18f, 0.35f, 0.08f, 1f);  // 深绿色
    private static readonly Color GreenOverlay = new Color(0.24f, 0.42f, 0.10f, 0.5f);
    private static readonly Color GoldColor = new Color(1f, 0.84f, 0f, 1f);           // 金色
    private static readonly Color WhiteSemi = new Color(1f, 1f, 1f, 0.8f);
    private static readonly Color BlackOverlay = new Color(0f, 0f, 0f, 0.75f);
    private static readonly Color CardBgColor = new Color(1f, 1f, 1f, 0.08f);
    private static readonly Color CardBorderColor = new Color(1f, 1f, 1f, 0.2f);
    private static readonly Color CardSelectedBorderColor = new Color(1f, 0.84f, 0f, 0.5f);
    private static readonly Color ButtonStartColor = new Color(1f, 0.84f, 0f, 1f);    // 金色按钮
    private static readonly Color ButtonShopColor = new Color(0.29f, 0.56f, 0.85f, 1f); // 蓝色按钮
    private static readonly Color ButtonArrowColor = new Color(0f, 0f, 0f, 0.4f);
    private static readonly Color PanelTransparent = new Color(0f, 0f, 0f, 0.85f);
    private static readonly Color DotActiveColor = new Color(1f, 0.84f, 0f, 1f);
    private static readonly Color DotInactiveColor = new Color(1f, 1f, 1f, 0.3f);

    [MenuItem("Tools/Build Character Select UI")]
    public static void ShowWindow()
    {
        var window = GetWindow<CharacterSelectUIBuilder>("生成角色选择UI");
        window.minSize = new Vector2(400, 500);
    }

    private void OnGUI()
    {
        GUILayout.Label("🎨 一键生成角色选择UI", EditorStyles.boldLabel);
        GUILayout.Space(10);

        // 选项
        EditorGUILayout.BeginVertical("box");
        GUILayout.Label("生成选项", EditorStyles.boldLabel);
        GUILayout.Space(5);

        buildInCurrentScene = EditorGUILayout.Toggle("在当前场景中生成", buildInCurrentScene);
        createNewScene = EditorGUILayout.Toggle("创建新场景(CharacterSelect)", createNewScene);
        createCharacterDataAssets = EditorGUILayout.Toggle("自动创建角色数据资产", createCharacterDataAssets);
        addToBuildSettings = EditorGUILayout.Toggle("添加到Build Settings", addToBuildSettings);

        if (createNewScene)
        {
            newSceneName = EditorGUILayout.TextField("场景名称", newSceneName);
        }

        EditorGUILayout.EndVertical();
        GUILayout.Space(10);

        // 说明
        EditorGUILayout.BeginVertical("box");
        GUILayout.Label("功能说明", EditorStyles.boldLabel);
        GUILayout.Label("• 创建完整Canvas层级和所有UI元素");
        GUILayout.Label("• 生成角色卡片/商店物品/点指示器预制体");
        GUILayout.Label("• 生成CharacterData ScriptableObject资产(6个角色)");
        GUILayout.Label("• 自动挂载所有组件引用到CharacterSelectManager");
        GUILayout.Label("• 创建GameDataManager跨场景单例");
        EditorGUILayout.EndVertical();
        GUILayout.Space(10);

        // 角色预览
        EditorGUILayout.BeginVertical("box");
        GUILayout.Label("角色阵容", EditorStyles.boldLabel);
        DrawCharacterPreview("🐱 橘猫  HP:100 ATK:10  默认拥有");
        DrawCharacterPreview("🐈 黑猫  HP:120 ATK:12  500💰");
        DrawCharacterPreview("🐕 柴犬  HP:150 ATK:15  1000💰");
        DrawCharacterPreview("🦊 狐狸  HP:130 ATK:18  1500💰");
        DrawCharacterPreview("🐼 熊猫  HP:200 ATK:20  2000💰");
        DrawCharacterPreview("🐅 老虎  HP:180 ATK:25  3000💰");
        EditorGUILayout.EndVertical();
        GUILayout.Space(10);

        // 生成按钮
        GUI.backgroundColor = new Color(0.2f, 0.8f, 0.2f);
        if (GUILayout.Button("🚀 一键生成UI", GUILayout.Height(50)))
        {
            BuildAll();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(10);

        // 清理按钮
        GUI.backgroundColor = new Color(0.9f, 0.3f, 0.3f);
        if (GUILayout.Button("🗑 删除角色选择UI (当前场景)", GUILayout.Height(30)))
        {
            RemoveCharacterSelectUI();
        }
        GUI.backgroundColor = Color.white;
    }

    private void DrawCharacterPreview(string info)
    {
        EditorGUILayout.LabelField($"  {info}", EditorStyles.miniLabel);
    }

    // ==================== 主入口 ====================

    [MenuItem("Tools/Build Character Select UI (Quick Build)", false, 101)]
    public static void QuickBuild()
    {
        buildInCurrentScene_BACKING = true;
        createNewScene_BACKING = true;
        createCharacterDataAssets_BACKING = true;
        addToBuildSettings_BACKING = true;
        newSceneName_BACKING = "CharacterSelect";
        BuildAllInternal();
    }

    private static bool buildInCurrentScene_BACKING = true;
    private static bool createNewScene_BACKING = true;
    private static bool createCharacterDataAssets_BACKING = true;
    private static bool addToBuildSettings_BACKING = true;
    private static string newSceneName_BACKING = "CharacterSelect";

    private void BuildAll()
    {
        buildInCurrentScene_BACKING = buildInCurrentScene;
        createNewScene_BACKING = createNewScene;
        createCharacterDataAssets_BACKING = createCharacterDataAssets;
        addToBuildSettings_BACKING = addToBuildSettings;
        newSceneName_BACKING = newSceneName;
        BuildAllInternal();
    }

    private static void BuildAllInternal()
    {
        Debug.Log("🚀 开始一键生成角色选择UI...");

        // 1. 创建角色数据资产
        if (createCharacterDataAssets_BACKING)
            CreateCharacterDataAssets();

        // 2. 创建新场景或使用当前场景
        Scene targetScene;
        if (createNewScene_BACKING)
        {
            targetScene = CreateNewScene();
        }
        else
        {
            targetScene = SceneManager.GetActiveScene();
            if (buildInCurrentScene_BACKING == false) return;
        }

        // 3. 清除已存在的角色选择UI
        RemoveCharacterSelectUIInternal();

        // 4. 创建预制体文件夹
        string prefabFolder = "Assets/Prefabs/CharacterSelect";
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(prefabFolder))
            AssetDatabase.CreateFolder("Assets/Prefabs", "CharacterSelect");

        // 5. 创建预制体
        GameObject dotPrefab = CreateDotPrefab(prefabFolder);
        GameObject cardPrefab = CreateCharacterCardPrefab(prefabFolder);
        GameObject shopItemPrefab = CreateShopItemPrefab(prefabFolder);

        // 6. 构建Canvas层级
        BuildCanvasHierarchy(dotPrefab, cardPrefab, shopItemPrefab);

        // 7. 创建GameDataManager
        BuildGameDataManager();

        // 8. 添加到BuildSettings
        if (addToBuildSettings_BACKING)
            AddSceneToBuildSettings(targetScene);

        // 9. 保存
        EditorSceneManager.MarkSceneDirty(targetScene);
        EditorSceneManager.SaveScene(targetScene);

        AssetDatabase.Refresh();

        Debug.Log("✅ 角色选择UI生成完成！");
        Debug.Log("📋 下一步:");
        Debug.Log("  1. 检查 Scene 中的 Canvas 层级是否正确");
        Debug.Log("  2. 如有角色图片，拖入生成的 CharacterData 资产");
        Debug.Log("  3. 点击 Play 测试滑动选择功能");
        EditorUtility.DisplayDialog("✅ 生成完成",
            "角色选择UI已创建完毕！\n\n" +
            "📋 下一步:\n" +
            "• 检查 Canvas 层级是否正确\n" +
            "• 拖入角色 Sprite 到 CharacterData 资产\n" +
            "• 点击 Play 测试滑动/选择/商店功能",
            "确定");
    }

    // ==================== 1. 创建角色数据资产 ====================

    private static void CreateCharacterDataAssets()
    {
        string folder = "Assets/ScriptableObjects/Characters";
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Characters");

        CreateSingleCharacterData("橘猫", 100, 10, 5f, 1.5f, 3, 0, true, folder);
        CreateSingleCharacterData("黑猫", 120, 12, 5.2f, 1.6f, 3, 500, false, folder);
        CreateSingleCharacterData("柴犬", 150, 15, 5.5f, 1.8f, 3, 1000, false, folder);
        CreateSingleCharacterData("狐狸", 130, 18, 6f, 2f, 3, 1500, false, folder);
        CreateSingleCharacterData("熊猫", 200, 20, 4.5f, 2.2f, 4, 2000, false, folder);
        CreateSingleCharacterData("老虎", 180, 25, 5.8f, 1.9f, 3, 3000, false, folder);

        AssetDatabase.Refresh();
        Debug.Log("📦 已创建6个角色数据资产");
    }

    private static void CreateSingleCharacterData(string name, int hp, int atk, float speed, float pickup, int weapons, int price, bool defaultUnlocked, string folder)
    {
        string assetPath = $"{folder}/{name}.asset";

        // 如果已存在则更新
        CharacterData existingData = AssetDatabase.LoadAssetAtPath<CharacterData>(assetPath);
        if (existingData != null)
        {
            existingData.characterName = name;
            existingData.baseHP = hp;
            existingData.baseAttack = atk;
            existingData.baseMoveSpeed = speed;
            existingData.basePickupRange = pickup;
            existingData.baseMaxWeapons = weapons;
            existingData.unlockPrice = price;
            existingData.isDefaultUnlocked = defaultUnlocked;
            EditorUtility.SetDirty(existingData);
            return;
        }

        CharacterData data = ScriptableObject.CreateInstance<CharacterData>();
        data.characterName = name;
        data.baseHP = hp;
        data.baseAttack = atk;
        data.baseMoveSpeed = speed;
        data.basePickupRange = pickup;
        data.baseMaxWeapons = weapons;
        data.unlockPrice = price;
        data.isDefaultUnlocked = defaultUnlocked;

        AssetDatabase.CreateAsset(data, assetPath);
    }

    // ==================== 2. 创建新场景 ====================

    private static Scene CreateNewScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(scene, $"Assets/Scenes/{newSceneName_BACKING}.unity");
        Debug.Log($"📁 已创建新场景: {newSceneName_BACKING}");
        return scene;
    }

    // ==================== 3. 清除已存在的角色选择UI ====================

    [MenuItem("Tools/Remove Character Select UI", false, 102)]
    public static void RemoveCharacterSelectUI()
    {
        RemoveCharacterSelectUIInternal();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private static void RemoveCharacterSelectUIInternal()
    {
        var scene = SceneManager.GetActiveScene();
        var rootObjects = scene.GetRootGameObjects();

        foreach (var obj in rootObjects)
        {
            if (obj.name == "CharacterSelectCanvas" || obj.name == "GameDataManager")
            {
                Object.DestroyImmediate(obj);
                Debug.Log($"🗑 已删除: {obj.name}");
            }
        }
    }

    // ==================== 4. 创建预制体 ====================

    private static GameObject CreateDotPrefab(string folder)
    {
        string path = $"{folder}/DotIndicator.prefab";

        // 已存在则删除重建
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        GameObject dot = new GameObject("Dot");
        Image img = dot.AddComponent<Image>();
        img.color = DotInactiveColor;

        RectTransform rt = dot.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(12, 12);

        // 创建一个圆形精灵
        Texture2D tex = new Texture2D(32, 32);
        Color[] pixels = new Color[32 * 32];
        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++)
            {
                float dx = x - 15.5f;
                float dy = y - 15.5f;
                pixels[y * 32 + x] = (dx * dx + dy * dy <= 15 * 15) ? Color.white : Color.clear;
            }
        tex.SetPixels(pixels);
        tex.Apply();

        string texPath = "Assets/Prefabs/CharacterSelect/DotCircle.png";
        File.WriteAllBytes(texPath, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(texPath);

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (sprite != null)
            img.sprite = sprite;

        PrefabUtility.SaveAsPrefabAsset(dot, path);
        Object.DestroyImmediate(dot);

        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    private static GameObject CreateCharacterCardPrefab(string folder)
    {
        string path = $"{folder}/CharacterCard.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        // 根节点
        GameObject card = new GameObject("CharacterCard", typeof(RectTransform));
        RectTransform cardRT = card.GetComponent<RectTransform>();
        cardRT.sizeDelta = new Vector2(240, 340);
        cardRT.anchorMin = new Vector2(0.5f, 0.5f);
        cardRT.anchorMax = new Vector2(0.5f, 0.5f);

        // 背景图片
        Image cardBg = card.AddComponent<Image>();
        cardBg.color = CardBgColor;

        // 卡片边框效果 (用Outline组件)
        var outline = card.GetComponent<Outline>();
        if (outline == null) outline = card.AddComponent<Outline>();
        outline.effectColor = CardBorderColor;
        outline.effectDistance = new Vector2(2, 2);

        // 添加 CharacterCardUI 脚本
        card.AddComponent<CharacterCardUI>();
        card.AddComponent<CanvasGroup>();

        // --- 角色图片容器 ---
        GameObject imgWrapper = new GameObject("ImageWrapper", typeof(RectTransform));
        imgWrapper.transform.SetParent(card.transform, false);
        RectTransform imgWrapperRT = imgWrapper.GetComponent<RectTransform>();
        imgWrapperRT.anchorMin = new Vector2(0.5f, 0.85f);
        imgWrapperRT.anchorMax = new Vector2(0.5f, 0.85f);
        imgWrapperRT.sizeDelta = new Vector2(160, 160);
        imgWrapperRT.anchoredPosition = Vector2.zero;

        // 圆形遮罩用圆形Image
        GameObject characterImg = new GameObject("CharacterImage", typeof(RectTransform));
        characterImg.transform.SetParent(imgWrapper.transform, false);
        RectTransform charImgRT = characterImg.GetComponent<RectTransform>();
        charImgRT.sizeDelta = new Vector2(140, 140);
        charImgRT.anchoredPosition = Vector2.zero;
        Image charImage = characterImg.AddComponent<Image>();
        charImage.color = Color.white;
        charImage.preserveAspect = true;

        // --- 角色图片黑色遮罩 (characterImageMask) ---
        GameObject imgMask = new GameObject("CharacterImageMask", typeof(RectTransform));
        imgMask.transform.SetParent(imgWrapper.transform, false);
        RectTransform imgMaskRT = imgMask.GetComponent<RectTransform>();
        imgMaskRT.sizeDelta = new Vector2(140, 140);
        imgMaskRT.anchoredPosition = Vector2.zero;
        Image imgMaskImg = imgMask.AddComponent<Image>();
        imgMaskImg.color = new Color(0, 0, 0, 0.7f);

        // --- 锁定覆盖层 ---
        GameObject lockOverlay = new GameObject("LockOverlay", typeof(RectTransform));
        lockOverlay.transform.SetParent(imgWrapper.transform, false);
        RectTransform lockRT = lockOverlay.GetComponent<RectTransform>();
        lockRT.sizeDelta = new Vector2(160, 160);
        lockRT.anchoredPosition = Vector2.zero;
        Image lockBg = lockOverlay.AddComponent<Image>();
        lockBg.color = BlackOverlay;

        // 锁定图标子元素
        GameObject lockIcon = new GameObject("LockIcon", typeof(RectTransform));
        lockIcon.transform.SetParent(lockOverlay.transform, false);
        RectTransform lockIconRT = lockIcon.GetComponent<RectTransform>();
        lockIconRT.anchoredPosition = new Vector2(0, 10);
        Text lockIconText = lockIcon.AddComponent<Text>();
        lockIconText.text = "🔒";
        lockIconText.fontSize = 32;
        lockIconText.alignment = TextAnchor.MiddleCenter;
        lockIconText.color = Color.white;
        lockIconText.font = GetSafeFont();
        lockIconRT.sizeDelta = new Vector2(60, 40);

        // 价格文本
        GameObject priceText = new GameObject("PriceText", typeof(RectTransform));
        priceText.transform.SetParent(lockOverlay.transform, false);
        RectTransform priceRT = priceText.GetComponent<RectTransform>();
        priceRT.anchoredPosition = new Vector2(0, -25);
        priceRT.sizeDelta = new Vector2(100, 30);
        Text priceTxt = priceText.AddComponent<Text>();
        priceTxt.text = "";
        priceTxt.fontSize = 14;
        priceTxt.alignment = TextAnchor.MiddleCenter;
        priceTxt.color = GoldColor;
        priceTxt.font = GetSafeFont();

        // --- 角色名字 ---
        GameObject nameObj = new GameObject("NameText", typeof(RectTransform));
        nameObj.transform.SetParent(card.transform, false);
        RectTransform nameRT = nameObj.GetComponent<RectTransform>();
        nameRT.anchorMin = new Vector2(0.5f, 0.3f);
        nameRT.anchorMax = new Vector2(0.5f, 0.3f);
        nameRT.sizeDelta = new Vector2(160, 30);
        nameRT.anchoredPosition = Vector2.zero;
        Text nameTxt = nameObj.AddComponent<Text>();
        nameTxt.text = "角色名";
        nameTxt.fontSize = 20;
        nameTxt.fontStyle = FontStyle.Bold;
        nameTxt.alignment = TextAnchor.MiddleCenter;
        nameTxt.color = WhiteSemi;
        nameTxt.font = GetSafeFont();

        // --- 属性文本容器 ---
        GameObject statsObj = new GameObject("StatsContainer", typeof(RectTransform));
        statsObj.transform.SetParent(card.transform, false);
        RectTransform statsRT = statsObj.GetComponent<RectTransform>();
        statsRT.anchorMin = new Vector2(0.5f, 0.15f);
        statsRT.anchorMax = new Vector2(0.5f, 0.15f);
        statsRT.sizeDelta = new Vector2(180, 30);
        statsRT.anchoredPosition = Vector2.zero;

        // HP 和 ATK
        GameObject hpObj = new GameObject("HPText", typeof(RectTransform));
        hpObj.transform.SetParent(statsObj.transform, false);
        RectTransform hpRT = hpObj.GetComponent<RectTransform>();
        hpRT.anchoredPosition = new Vector2(-40, 0);
        hpRT.sizeDelta = new Vector2(80, 25);
        Text hpTxt = hpObj.AddComponent<Text>();
        hpTxt.text = "❤ 100";
        hpTxt.fontSize = 14;
        hpTxt.alignment = TextAnchor.MiddleCenter;
        hpTxt.color = WhiteSemi;
        hpTxt.font = GetSafeFont();

        GameObject atkObj = new GameObject("ATKText", typeof(RectTransform));
        atkObj.transform.SetParent(statsObj.transform, false);
        RectTransform atkRT = atkObj.GetComponent<RectTransform>();
        atkRT.anchoredPosition = new Vector2(40, 0);
        atkRT.sizeDelta = new Vector2(80, 25);
        Text atkTxt = atkObj.AddComponent<Text>();
        atkTxt.text = "⚔ 10";
        atkTxt.fontSize = 14;
        atkTxt.alignment = TextAnchor.MiddleCenter;
        atkTxt.color = WhiteSemi;
        atkTxt.font = GetSafeFont();

        // ---- 给 CharacterCardUI 挂载所有引用 ----
        CharacterCardUI cardUI = card.GetComponent<CharacterCardUI>();
        if (cardUI != null)
        {
            cardUI.characterImage = charImage;
            cardUI.characterImageMask = imgMaskImg;
            cardUI.lockOverlay = lockOverlay;
            cardUI.lockPriceText = priceTxt;
            cardUI.characterNameText = nameTxt;
            cardUI.hpText = hpTxt;
            cardUI.atkText = atkTxt;
            cardUI.canvasGroup = card.GetComponent<CanvasGroup>();
        }

        PrefabUtility.SaveAsPrefabAsset(card, path);
        Object.DestroyImmediate(card);

        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    private static GameObject CreateShopItemPrefab(string folder)
    {
        string path = $"{folder}/ShopItem.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        GameObject item = new GameObject("ShopItem", typeof(RectTransform));
        RectTransform itemRT = item.GetComponent<RectTransform>();
        itemRT.sizeDelta = new Vector2(160, 180);

        Image itemBg = item.AddComponent<Image>();
        itemBg.color = new Color(1f, 1f, 1f, 0.15f); // 半透明白底，在黑面板上可见

        Button itemButton = item.AddComponent<Button>();
        itemButton.targetGraphic = itemBg;

        var itemOutline = item.AddComponent<Outline>();
        itemOutline.effectColor = CardBorderColor;
        itemOutline.effectDistance = new Vector2(1, 1);

        item.AddComponent<ShopItemUI>();

        // 角色图标
        GameObject iconObj = new GameObject("Icon", typeof(RectTransform));
        iconObj.transform.SetParent(item.transform, false);
        RectTransform iconRT = iconObj.GetComponent<RectTransform>();
        iconRT.anchorMin = new Vector2(0.5f, 0.75f);
        iconRT.anchorMax = new Vector2(0.5f, 0.75f);
        iconRT.sizeDelta = new Vector2(70, 70);
        iconRT.anchoredPosition = Vector2.zero;
        Image iconImg = iconObj.AddComponent<Image>();
        iconImg.color = new Color(0.5f, 0.5f, 0.5f, 1f); // 灰色占位，无sprite时可见

        // 名字
        GameObject sNameObj = new GameObject("Name", typeof(RectTransform));
        sNameObj.transform.SetParent(item.transform, false);
        RectTransform sNameRT = sNameObj.GetComponent<RectTransform>();
        sNameRT.anchorMin = new Vector2(0.5f, 0.4f);
        sNameRT.anchorMax = new Vector2(0.5f, 0.4f);
        sNameRT.sizeDelta = new Vector2(140, 25);
        sNameRT.anchoredPosition = Vector2.zero;
        Text sNameTxt = sNameObj.AddComponent<Text>();
        sNameTxt.text = "角色名";
        sNameTxt.fontSize = 14;
        sNameTxt.fontStyle = FontStyle.Bold;
        sNameTxt.alignment = TextAnchor.MiddleCenter;
        sNameTxt.color = Color.white;
        sNameTxt.font = GetSafeFont();

        // 价格/已拥有
        GameObject sPriceObj = new GameObject("Price", typeof(RectTransform));
        sPriceObj.transform.SetParent(item.transform, false);
        RectTransform sPriceRT = sPriceObj.GetComponent<RectTransform>();
        sPriceRT.anchorMin = new Vector2(0.5f, 0.15f);
        sPriceRT.anchorMax = new Vector2(0.5f, 0.15f);
        sPriceRT.sizeDelta = new Vector2(140, 25);
        sPriceRT.anchoredPosition = Vector2.zero;
        Text sPriceTxt = sPriceObj.AddComponent<Text>();
        sPriceTxt.text = "🪙 500";
        sPriceTxt.fontSize = 14;
        sPriceTxt.alignment = TextAnchor.MiddleCenter;
        sPriceTxt.color = GoldColor;
        sPriceTxt.font = GetSafeFont();

        // "已拥有"标记（初始隐藏）
        GameObject ownedBadge = new GameObject("OwnedBadge", typeof(RectTransform));
        ownedBadge.transform.SetParent(item.transform, false);
        RectTransform ownedBadgeRT = ownedBadge.GetComponent<RectTransform>();
        ownedBadgeRT.anchorMin = new Vector2(0.5f, 0.15f);
        ownedBadgeRT.anchorMax = new Vector2(0.5f, 0.15f);
        ownedBadgeRT.sizeDelta = new Vector2(100, 25);
        ownedBadgeRT.anchoredPosition = Vector2.zero;
        Text ownedBadgeTxt = ownedBadge.AddComponent<Text>();
        ownedBadgeTxt.text = "✔ 已拥有";
        ownedBadgeTxt.fontSize = 14;
        ownedBadgeTxt.alignment = TextAnchor.MiddleCenter;
        ownedBadgeTxt.color = Color.green;
        ownedBadgeTxt.font = GetSafeFont();
        ownedBadge.SetActive(false);

        // ---- 给 ShopItemUI 挂载所有引用 ----
        ShopItemUI shopUI = item.GetComponent<ShopItemUI>();
        if (shopUI != null)
        {
            shopUI.characterImage = iconImg;
            shopUI.nameText = sNameTxt;
            shopUI.priceText = sPriceTxt;
            shopUI.purchaseButton = itemButton;
            shopUI.ownedBadge = ownedBadge;
            shopUI.priceGroup = sPriceObj; // 价格对象作为priceGroup
        }

        PrefabUtility.SaveAsPrefabAsset(item, path);
        Object.DestroyImmediate(item);

        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    // ==================== 5. 构建Canvas层级 ====================

    private static void BuildCanvasHierarchy(GameObject dotPrefab, GameObject cardPrefab, GameObject shopItemPrefab)
    {
        // --- Canvas ---
        GameObject canvasObj = new GameObject("CharacterSelectCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // --- Background ---
        GameObject bg = CreateUIElement("Background", canvasObj.transform);
        RectTransform bgRT = bg.GetComponent<RectTransform>();
        StretchFull(bgRT);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = DarkGreenBg;

        // 草地纹理叠加层
        GameObject grassOverlay = CreateUIElement("GrassOverlay", canvasObj.transform);
        RectTransform grassRT = grassOverlay.GetComponent<RectTransform>();
        StretchFull(grassRT);
        Image grassImg = grassOverlay.AddComponent<Image>();
        grassImg.color = GreenOverlay;

        // --- 顶部金币面板 ---
        GameObject coinPanel = CreateUIElement("CoinPanel", canvasObj.transform);
        RectTransform coinPanelRT = coinPanel.GetComponent<RectTransform>();
        coinPanelRT.anchorMin = new Vector2(0.85f, 0.97f);
        coinPanelRT.anchorMax = new Vector2(0.85f, 0.97f);
        coinPanelRT.sizeDelta = new Vector2(140, 40);
        coinPanelRT.anchoredPosition = Vector2.zero;

        GameObject coinIcon = CreateUIElement("CoinIcon", coinPanel.transform);
        RectTransform coinIconRT = coinIcon.GetComponent<RectTransform>();
        coinIconRT.anchorMin = new Vector2(0, 0.5f);
        coinIconRT.anchorMax = new Vector2(0, 0.5f);
        coinIconRT.sizeDelta = new Vector2(30, 30);
        coinIconRT.anchoredPosition = new Vector2(15, 0);
        Text coinIconTxt = coinIcon.AddComponent<Text>();
        coinIconTxt.text = "🪙";
        coinIconTxt.fontSize = 22;
        coinIconTxt.alignment = TextAnchor.MiddleCenter;
        coinIconTxt.font = GetSafeFont();

        GameObject coinTextObj = CreateUIElement("CoinText", coinPanel.transform);
        RectTransform coinTextRT = coinTextObj.GetComponent<RectTransform>();
        coinTextRT.anchorMin = new Vector2(0, 0.5f);
        coinTextRT.anchorMax = new Vector2(1, 0.5f);
        coinTextRT.sizeDelta = new Vector2(0, 30);
        coinTextRT.anchoredPosition = new Vector2(20, 0);
        Text coinTxt = coinTextObj.AddComponent<Text>();
        coinTxt.text = "1000";
        coinTxt.fontSize = 22;
        coinTxt.fontStyle = FontStyle.Bold;
        coinTxt.alignment = TextAnchor.MiddleLeft;
        coinTxt.color = Color.white;
        coinTxt.font = GetSafeFont();

        // --- 标题 ---
        GameObject titleObj = CreateUIElement("Title", canvasObj.transform);
        RectTransform titleRT = titleObj.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 0.92f);
        titleRT.anchorMax = new Vector2(0.5f, 0.92f);
        titleRT.sizeDelta = new Vector2(500, 60);
        titleRT.anchoredPosition = Vector2.zero;
        Text titleTxt = titleObj.AddComponent<Text>();
        titleTxt.text = "选择角色";
        titleTxt.fontSize = 48;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.color = Color.white;
        titleTxt.font = GetSafeFont();
        // 添加描边效果
        var titleOutline = titleObj.AddComponent<Outline>();
        titleOutline.effectColor = DarkGreenBg;
        titleOutline.effectDistance = new Vector2(2, 2);

        // --- 提示文字 ---
        GameObject hintObj = CreateUIElement("HintText", canvasObj.transform);
        RectTransform hintRT = hintObj.GetComponent<RectTransform>();
        hintRT.anchorMin = new Vector2(0.5f, 0.88f);
        hintRT.anchorMax = new Vector2(0.5f, 0.88f);
        hintRT.sizeDelta = new Vector2(400, 30);
        hintRT.anchoredPosition = Vector2.zero;
        Text hintTxt = hintObj.AddComponent<Text>();
        hintTxt.text = "← 左右滑动选择 →";
        hintTxt.fontSize = 18;
        hintTxt.alignment = TextAnchor.MiddleCenter;
        hintTxt.color = new Color(1, 1, 1, 0.5f);
        hintTxt.font = GetSafeFont();

        // --- 角色信息面板 ---
        GameObject infoPanel = CreateUIElement("CharacterInfoPanel", canvasObj.transform);
        RectTransform infoPanelRT = infoPanel.GetComponent<RectTransform>();
        infoPanelRT.anchorMin = new Vector2(0.5f, 0.78f);
        infoPanelRT.anchorMax = new Vector2(0.5f, 0.78f);
        infoPanelRT.sizeDelta = new Vector2(400, 50);
        infoPanelRT.anchoredPosition = Vector2.zero;

        // 名字
        GameObject charNameObj = CreateUIElement("CharacterNameText", infoPanel.transform);
        RectTransform charNameRT = charNameObj.GetComponent<RectTransform>();
        charNameRT.anchorMin = new Vector2(0.5f, 1f);
        charNameRT.anchorMax = new Vector2(0.5f, 1f);
        charNameRT.sizeDelta = new Vector2(300, 30);
        charNameRT.anchoredPosition = Vector2.zero;
        Text charNameTxt = charNameObj.AddComponent<Text>();
        charNameTxt.text = "橘猫";
        charNameTxt.fontSize = 30;
        charNameTxt.fontStyle = FontStyle.Bold;
        charNameTxt.alignment = TextAnchor.MiddleCenter;
        charNameTxt.color = Color.white;
        charNameTxt.font = GetSafeFont();

        // 属性行
        GameObject statsRow = CreateUIElement("StatsRow", infoPanel.transform);
        RectTransform statsRowRT = statsRow.GetComponent<RectTransform>();
        statsRowRT.anchorMin = new Vector2(0.5f, 0f);
        statsRowRT.anchorMax = new Vector2(0.5f, 0f);
        statsRowRT.sizeDelta = new Vector2(300, 25);
        statsRowRT.anchoredPosition = Vector2.zero;

        // HP
        GameObject hpTextObj = CreateUIElement("CharHPText", statsRow.transform);
        RectTransform hpTextRT = hpTextObj.GetComponent<RectTransform>();
        hpTextRT.anchoredPosition = new Vector2(-60, 0);
        hpTextRT.sizeDelta = new Vector2(100, 25);
        Text hpTxt = hpTextObj.AddComponent<Text>();
        hpTxt.text = "❤ 100";
        hpTxt.fontSize = 16;
        hpTxt.alignment = TextAnchor.MiddleCenter;
        hpTxt.color = WhiteSemi;
        hpTxt.fontStyle = FontStyle.Bold;
        hpTxt.font = GetSafeFont();

        // ATK
        GameObject atkTextObj = CreateUIElement("CharATKText", statsRow.transform);
        RectTransform atkTextRT = atkTextObj.GetComponent<RectTransform>();
        atkTextRT.anchoredPosition = new Vector2(60, 0);
        atkTextRT.sizeDelta = new Vector2(100, 25);
        Text atkTxt = atkTextObj.AddComponent<Text>();
        atkTxt.text = "⚔ 10";
        atkTxt.fontSize = 16;
        atkTxt.alignment = TextAnchor.MiddleCenter;
        atkTxt.color = WhiteSemi;
        atkTxt.fontStyle = FontStyle.Bold;
        atkTxt.font = GetSafeFont();

        // --- 角色卡片容器区域 ---
        GameObject cardArea = CreateUIElement("CardArea", canvasObj.transform);
        RectTransform cardAreaRT = cardArea.GetComponent<RectTransform>();
        cardAreaRT.anchorMin = new Vector2(0f, 0.35f);
        cardAreaRT.anchorMax = new Vector2(1f, 0.75f);
        cardAreaRT.sizeDelta = Vector2.zero;
        cardAreaRT.anchoredPosition = Vector2.zero;
        Image cardAreaImg = cardArea.AddComponent<Image>();
        cardAreaImg.color = Color.clear;
        cardAreaImg.raycastTarget = false;  // 不阻挡下层按钮点击

        // CardsContainer（滑动容器）
        GameObject cardsContainer = CreateUIElement("CardsContainer", cardArea.transform);
        RectTransform cardsContainerRT = cardsContainer.GetComponent<RectTransform>();
        cardsContainerRT.anchorMin = new Vector2(0.5f, 0.5f);
        cardsContainerRT.anchorMax = new Vector2(0.5f, 0.5f);
        cardsContainerRT.sizeDelta = new Vector2(2000, 350);
        cardsContainerRT.anchoredPosition = Vector2.zero;
        cardsContainer.AddComponent<Image>().color = Color.clear;
        cardsContainer.AddComponent<DragHandler>();

        // --- 左右箭头 ---
        GameObject leftArrow = CreateArrowButton("LeftArrow", new Vector2(0.05f, 0.5f), "◀", canvasObj.transform);
        GameObject rightArrow = CreateArrowButton("RightArrow", new Vector2(0.95f, 0.5f), "▶", canvasObj.transform);

        // --- 点指示器 ---
        GameObject dotsContainer = CreateUIElement("DotsContainer", canvasObj.transform);
        RectTransform dotsContainerRT = dotsContainer.GetComponent<RectTransform>();
        dotsContainerRT.anchorMin = new Vector2(0.5f, 0.28f);
        dotsContainerRT.anchorMax = new Vector2(0.5f, 0.28f);
        dotsContainerRT.sizeDelta = new Vector2(300, 30);
        dotsContainerRT.anchoredPosition = Vector2.zero;
        HorizontalLayoutGroup dotsLayout = dotsContainer.AddComponent<HorizontalLayoutGroup>();
        dotsLayout.childAlignment = TextAnchor.MiddleCenter;
        dotsLayout.spacing = 12;
        dotsLayout.childControlWidth = false;
        dotsLayout.childControlHeight = false;

        // --- 底部按钮 ---
        // 开始游戏按钮
        GameObject startBtn = CreateButton("StartButton", "开始游戏", ButtonStartColor,
            new Vector2(0.5f, 0.15f), new Vector2(400, 70), canvasObj.transform);

        // 商店按钮
        GameObject shopBtn = CreateButton("ShopButton", "🛒 商店", ButtonShopColor,
            new Vector2(0.5f, 0.06f), new Vector2(400, 60), canvasObj.transform);

        // ====== 商店面板 (初始隐藏) ======
        GameObject shopPanel = CreateUIElement("ShopPanel", canvasObj.transform);
        RectTransform shopPanelRT = shopPanel.GetComponent<RectTransform>();
        StretchFull(shopPanelRT);
        Image shopPanelBg = shopPanel.AddComponent<Image>();
        shopPanelBg.color = PanelTransparent;
        shopPanelBg.raycastTarget = true;
        shopPanel.AddComponent<ShopPanelHelper>();  // 面板激活时自动刷新商店内容
        shopPanel.SetActive(false);

        // 商店标题栏
        GameObject shopHeader = CreateUIElement("ShopHeader", shopPanel.transform);
        RectTransform shopHeaderRT = shopHeader.GetComponent<RectTransform>();
        shopHeaderRT.anchorMin = new Vector2(0, 0.9f);
        shopHeaderRT.anchorMax = new Vector2(1, 0.97f);
        shopHeaderRT.sizeDelta = Vector2.zero;
        shopHeaderRT.anchoredPosition = Vector2.zero;

        // 商店标题(子对象)
        GameObject shopTitleObj = CreateUIElement("ShopTitleLabel", shopHeader.transform);
        RectTransform shopTitleRT = shopTitleObj.GetComponent<RectTransform>();
        shopTitleRT.anchorMin = new Vector2(0, 0);
        shopTitleRT.anchorMax = new Vector2(0.6f, 1);
        shopTitleRT.anchoredPosition = new Vector2(20, 0);
        shopTitleRT.sizeDelta = Vector2.zero;
        Text shopTitle = shopTitleObj.AddComponent<Text>();
        shopTitle.text = "🛒 角色商店";
        shopTitle.fontSize = 34;
        shopTitle.fontStyle = FontStyle.Bold;
        shopTitle.alignment = TextAnchor.MiddleLeft;
        shopTitle.color = GoldColor;
        shopTitle.font = GetSafeFont();

        // 商店金币
        GameObject shopCoinObj = CreateUIElement("ShopCoinDisplay", shopHeader.transform);
        RectTransform shopCoinObjRT = shopCoinObj.GetComponent<RectTransform>();
        shopCoinObjRT.anchorMin = new Vector2(0.65f, 0f);
        shopCoinObjRT.anchorMax = new Vector2(0.9f, 1f);
        shopCoinObjRT.sizeDelta = Vector2.zero;
        shopCoinObjRT.anchoredPosition = Vector2.zero;
        Text shopCoinTxt = shopCoinObj.AddComponent<Text>();
        shopCoinTxt.text = "🪙 1000";
        shopCoinTxt.fontSize = 22;
        shopCoinTxt.fontStyle = FontStyle.Bold;
        shopCoinTxt.alignment = TextAnchor.MiddleRight;
        shopCoinTxt.color = GoldColor;
        shopCoinTxt.font = GetSafeFont();

        // 关闭按钮
        GameObject closeBtn = CreateUIElement("CloseButton", shopHeader.transform);
        if (closeBtn == null) { Debug.LogError("CloseButton creation failed!"); return; }
        
        RectTransform closeBtnRT = closeBtn.GetComponent<RectTransform>();
        closeBtnRT.anchorMin = new Vector2(0.9f, 0.5f);
        closeBtnRT.anchorMax = new Vector2(0.9f, 0.5f);
        closeBtnRT.sizeDelta = new Vector2(50, 50);
        closeBtnRT.anchoredPosition = Vector2.zero;
        
        Image closeImg = closeBtn.AddComponent<Image>();
        closeImg.color = new Color(1, 1, 1, 0.1f);
        
        Button closeButtonComp = closeBtn.AddComponent<Button>();
        closeButtonComp.targetGraphic = closeImg;

        // 关闭按钮的文字用子对象避免与Button冲突
        GameObject closeLabel = CreateUIElement("CloseLabel", closeBtn.transform);
        Text closeTxt = closeLabel.AddComponent<Text>();
        closeTxt.text = "X";
        closeTxt.fontSize = 28;
        closeTxt.alignment = TextAnchor.MiddleCenter;
        closeTxt.color = Color.white;
        closeTxt.raycastTarget = false;
        closeTxt.font = GetSafeFont();
        
        RectTransform closeLabelRT = closeLabel.GetComponent<RectTransform>();
        closeLabelRT.anchorMin = Vector2.zero;
        closeLabelRT.anchorMax = Vector2.one;
        closeLabelRT.sizeDelta = Vector2.zero;
        closeLabelRT.anchoredPosition = Vector2.zero;

        // 商店网格容器
        GameObject shopScrollView = CreateUIElement("ShopScrollView", shopPanel.transform);
        RectTransform shopScrollRT = shopScrollView.GetComponent<RectTransform>();
        shopScrollRT.anchorMin = new Vector2(0, 0.05f);
        shopScrollRT.anchorMax = new Vector2(1, 0.88f);
        shopScrollRT.sizeDelta = Vector2.zero;
        shopScrollRT.anchoredPosition = Vector2.zero;

        ScrollRect scrollRect = shopScrollView.AddComponent<ScrollRect>();
        Image scrollBgImg = shopScrollView.AddComponent<Image>();
        scrollBgImg.color = Color.clear;
        Mask scrollMask = shopScrollView.AddComponent<Mask>();
        scrollMask.showMaskGraphic = false;

        GameObject shopViewport = CreateUIElement("Viewport", shopScrollView.transform);
        RectTransform shopViewportRT = shopViewport.GetComponent<RectTransform>();
        StretchFull(shopViewportRT);
        shopViewport.AddComponent<Image>().color = Color.clear;
        shopViewport.AddComponent<Mask>();

        GameObject shopContent = CreateUIElement("ShopGridContainer", shopViewport.transform);
        RectTransform shopContentRT = shopContent.GetComponent<RectTransform>();
        shopContentRT.anchorMin = new Vector2(0, 1f);
        shopContentRT.anchorMax = new Vector2(0, 1f);
        shopContentRT.pivot = new Vector2(0, 1);
        shopContentRT.sizeDelta = new Vector2(0, 400);
        shopContentRT.anchoredPosition = Vector2.zero;

        GridLayoutGroup gridLayout = shopContent.AddComponent<GridLayoutGroup>();
        gridLayout.cellSize = new Vector2(160, 180);
        gridLayout.spacing = new Vector2(15, 15);
        gridLayout.padding = new RectOffset(30, 30, 20, 20);
        gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
        gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
        gridLayout.childAlignment = TextAnchor.UpperCenter;

        ContentSizeFitter contentFitter = shopContent.AddComponent<ContentSizeFitter>();
        contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.content = shopContentRT;
        scrollRect.viewport = shopViewportRT;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;

        // ====== 挂载 CharacterSelectManager 到 Canvas ======
        CharacterSelectManager manager = canvasObj.AddComponent<CharacterSelectManager>();
        manager.gameSceneName = "Main";

        // 赋值所有引用
        manager.cardsContainer = cardsContainerRT;
        manager.characterCardPrefab = cardPrefab;
        manager.cardSpacing = 300f;
        manager.swipeSpeed = 10f;

        manager.dotsContainer = dotsContainerRT;
        manager.dotPrefab = dotPrefab;

        manager.coinText = coinTxt;
        manager.characterNameText = charNameTxt;
        manager.characterHPText = hpTxt;
        manager.characterATKText = atkTxt;
        manager.hintText = hintTxt;

        manager.startButton = startBtn.GetComponent<Button>();
        manager.shopButton = shopBtn.GetComponent<Button>();
        manager.leftArrowButton = leftArrow.GetComponent<Button>();
        manager.rightArrowButton = rightArrow.GetComponent<Button>();

        // 挂载 SceneLoadButton 作为双重保障（按钮点击跳转Main场景）
        var sceneLoadBtn = startBtn.AddComponent<SceneLoadButton>();
        sceneLoadBtn.targetSceneName = "Main";
        sceneLoadBtn.requireUnlockedCharacter = true;

        manager.shopPanel = shopPanel;
        manager.shopGridContainer = shopContentRT;
        manager.shopItemPrefab = shopItemPrefab;
        manager.shopCoinText = shopCoinTxt;

        // 商店关闭按钮逻辑
        closeButtonComp.onClick.AddListener(() => {
            shopPanel.SetActive(false);
        });

        Debug.Log("🎨 Canvas层级构建完成");
    }

    // ==================== 6. 创建 GameDataManager ====================

    private static void BuildGameDataManager()
    {
        // 检查场景中是否已存在
        var existing = Object.FindObjectOfType<GameDataManager>();
        if (existing != null)
        {
            Debug.Log("GameDataManager 已存在，刷新角色列表...");
            RefreshCharacterList(existing);
            return;
        }

        GameObject gdmObj = new GameObject("GameDataManager");
        GameDataManager gdm = gdmObj.AddComponent<GameDataManager>();

        // 加载所有CharacterData资产
        string folder = "Assets/ScriptableObjects/Characters";
        string[] guids = AssetDatabase.FindAssets("t:CharacterData", new[] { folder });

        gdm.allCharacters = new List<CharacterData>();
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            CharacterData data = AssetDatabase.LoadAssetAtPath<CharacterData>(assetPath);
            if (data != null)
                gdm.allCharacters.Add(data);
        }

        Debug.Log($"📊 GameDataManager 已创建，加载了 {gdm.allCharacters.Count} 个角色");
    }

    private static void RefreshCharacterList(GameDataManager gdm)
    {
        string folder = "Assets/ScriptableObjects/Characters";
        string[] guids = AssetDatabase.FindAssets("t:CharacterData", new[] { folder });

        gdm.allCharacters = new List<CharacterData>();
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            CharacterData data = AssetDatabase.LoadAssetAtPath<CharacterData>(assetPath);
            if (data != null && !gdm.allCharacters.Contains(data))
                gdm.allCharacters.Add(data);
        }

        EditorUtility.SetDirty(gdm);
    }

    // ==================== 7. 添加到 BuildSettings ====================

    private static void AddSceneToBuildSettings(Scene scene)
    {
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>(
            EditorBuildSettings.scenes);

        string scenePath = scene.path;
        bool exists = buildScenes.Exists(s => s.path == scenePath);
        if (!exists)
        {
            buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
            Debug.Log($"📋 场景已添加到 Build Settings: {scenePath}");
        }
    }

    // ==================== 辅助方法 ====================

    private static GameObject CreateUIElement(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        return obj;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }

    private static GameObject CreateButton(string name, string label, Color bgColor,
        Vector2 anchorPos, Vector2 size, Transform parent)
    {
        GameObject btnObj = CreateUIElement(name, parent);
        RectTransform btnRT = btnObj.GetComponent<RectTransform>();
        btnRT.anchorMin = anchorPos;
        btnRT.anchorMax = anchorPos;
        btnRT.sizeDelta = size;
        btnRT.anchoredPosition = Vector2.zero;

        // 背景
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = bgColor;

        // 添加按钮组件
        Button button = btnObj.AddComponent<Button>();
        button.targetGraphic = btnImg;

        ColorBlock colors = button.colors;
        colors.normalColor = bgColor;
        colors.highlightedColor = bgColor * 1.1f;
        colors.pressedColor = bgColor * 0.7f;
        colors.selectedColor = bgColor;
        colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        button.colors = colors;

        // 文字
        GameObject labelObj = CreateUIElement("Label", btnObj.transform);
        RectTransform labelRT = labelObj.GetComponent<RectTransform>();
        StretchFull(labelRT);
        Text labelTxt = labelObj.AddComponent<Text>();
        labelTxt.text = label;
        labelTxt.fontSize = 26;
        labelTxt.fontStyle = FontStyle.Bold;
        labelTxt.alignment = TextAnchor.MiddleCenter;
        labelTxt.font = GetSafeFont();

        // 文字颜色根据背景调整
        if (bgColor.r + bgColor.g + bgColor.b > 2f)
            labelTxt.color = new Color(0.3f, 0.2f, 0f, 1f); // 深色文字 for 金色按钮
        else
            labelTxt.color = Color.white;

        return btnObj;
    }

    private static GameObject CreateArrowButton(string name, Vector2 anchorPos, string label, Transform parent)
    {
        GameObject arrObj = CreateUIElement(name, parent);
        RectTransform arrRT = arrObj.GetComponent<RectTransform>();
        arrRT.anchorMin = anchorPos;
        arrRT.anchorMax = anchorPos;
        arrRT.sizeDelta = new Vector2(60, 60);
        arrRT.anchoredPosition = Vector2.zero;

        Image arrImg = arrObj.AddComponent<Image>();
        arrImg.color = ButtonArrowColor;

        Button arrButton = arrObj.AddComponent<Button>();
        arrButton.targetGraphic = arrImg;

        ColorBlock arrColors = arrButton.colors;
        arrColors.normalColor = ButtonArrowColor;
        arrColors.highlightedColor = new Color(0, 0, 0, 0.6f);
        arrColors.pressedColor = new Color(0, 0, 0, 0.3f);
        arrButton.colors = arrColors;

        GameObject arrLabel = CreateUIElement("Label", arrObj.transform);
        RectTransform arrLabelRT = arrLabel.GetComponent<RectTransform>();
        StretchFull(arrLabelRT);
        Text arrTxt = arrLabel.AddComponent<Text>();
        arrTxt.text = label;
        arrTxt.fontSize = 28;
        arrTxt.fontStyle = FontStyle.Bold;
        arrTxt.alignment = TextAnchor.MiddleCenter;
        arrTxt.color = Color.white;
        arrTxt.font = GetSafeFont();

        return arrObj;
    }

    /// <summary>
    /// 安全获取字体（避免不同Unity版本的LegacyRuntime.ttf兼容问题）
    /// </summary>
    private static Font GetSafeFont()
    {
        // 优先尝试 LegacyRuntime (Unity 内置)
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font != null) return font;

        // 回退：从操作系统加载 Arial
        font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        if (font != null) return font;

        // 最终回退：从系统字体目录加载
        font = Font.CreateDynamicFontFromOSFont("Calibri", 14);
        if (font != null) return font;

        Debug.LogWarning("[UIBuilder] 无法加载字体，使用默认字体。");
        return Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    private static Sprite ResourceFind(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // ==================== 辅助方法 - 从场景中移除 ====================
}
#endif
