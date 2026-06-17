using UnityEngine;

/// <summary>
/// 商店面板辅助组件 — 挂在 ShopPanel 上
/// 当面板被激活时（无论是代码打开还是手动在Editor中勾选），自动刷新内容
/// </summary>
public class ShopPanelHelper : MonoBehaviour
{
    private CharacterSelectManager manager;

    private void Awake()
    {
        manager = FindObjectOfType<CharacterSelectManager>();
    }

    private void OnEnable()
    {
        if (manager != null)
        {
            // 延迟一帧确保 Canvas 层级就绪
            StartCoroutine(RefreshNextFrame());
        }
        else
        {
            Debug.LogError("[ShopPanelHelper] 未找到 CharacterSelectManager！");
        }
    }

    private System.Collections.IEnumerator RefreshNextFrame()
    {
        yield return null;
        manager.RefreshShop();
    }
}
