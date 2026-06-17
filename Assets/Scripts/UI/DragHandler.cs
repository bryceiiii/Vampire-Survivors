using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 拖拽处理器 - 将此类挂在卡片容器上，实现滑动切换角色
/// 支持鼠标拖拽和触摸滑动
/// </summary>
public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private CharacterSelectManager manager;
    private bool isDragging = false;

    private void Start()
    {
        manager = CharacterSelectManager.instance;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        if (manager != null)
            manager.OnDragStart();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (manager != null)
            manager.OnDrag(eventData.delta);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        if (manager != null)
            manager.OnDragEnd();
    }
}
