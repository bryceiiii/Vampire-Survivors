#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 编辑器工具：修复按钮事件绑定
/// 对当前场景中已有的角色选择UI按钮补绑SceneLoadButton
/// </summary>
public static class CharacterSelectButtonFixer
{
    [MenuItem("Tools/Fix Character Select Buttons", false, 110)]
    public static void FixButtons()
    {
        int fixedCount = 0;

        // 查找 StartButton
        var startBtnGO = GameObject.Find("CharacterSelectCanvas/StartButton");
        if (startBtnGO != null)
        {
            var btn = startBtnGO.GetComponent<Button>();
            var sceneLoad = startBtnGO.GetComponent<SceneLoadButton>();

            if (btn != null && sceneLoad == null)
            {
                sceneLoad = startBtnGO.AddComponent<SceneLoadButton>();
                sceneLoad.targetSceneName = "Main";
                sceneLoad.requireUnlockedCharacter = true;
                EditorUtility.SetDirty(startBtnGO);
                fixedCount++;
                Debug.Log("✅ StartButton 已绑定 SceneLoadButton → Main");
            }

            // 清空之前可能有问题的onClick，确保SceneLoadButton接管
            btn.onClick.RemoveAllListeners();
            sceneLoad.ManualBind(); // 手动触发绑定
            EditorUtility.SetDirty(startBtnGO);
        }
        else
        {
            Debug.LogWarning("⚠ 未找到 StartButton，请确保场景中有 CharacterSelectCanvas。");
        }

        // 查找 ShopButton
        var shopBtnGO = GameObject.Find("CharacterSelectCanvas/ShopButton");
        if (shopBtnGO != null)
        {
            var shopBtn = shopBtnGO.GetComponent<Button>();
            if (shopBtn != null)
            {
                // 商店按钮需要ToggleShop功能 - 交给CharacterSelectManager
                Debug.Log("ℹ ShopButton 由 CharacterSelectManager 管理，无需额外修复。");
            }
        }

        // 查找关闭按钮
        var closeBtnGO = GameObject.Find("CharacterSelectCanvas/ShopPanel/ShopHeader/CloseButton");
        if (closeBtnGO != null)
        {
            var closeBtn = closeBtnGO.GetComponent<Button>();
            if (closeBtn != null)
            {
                closeBtn.onClick.RemoveAllListeners();
                closeBtn.onClick.AddListener(() =>
                {
                    var shopPanel = GameObject.Find("CharacterSelectCanvas/ShopPanel");
                    if (shopPanel != null) shopPanel.SetActive(false);
                });
                EditorUtility.SetDirty(closeBtnGO);
                fixedCount++;
                Debug.Log("✅ CloseButton 已绑定关闭商店事件");
            }
        }

        Debug.Log($"[CharacterSelectButtonFixer] 修复完成，共处理 {fixedCount} 个按钮。");
    }
}
#endif
