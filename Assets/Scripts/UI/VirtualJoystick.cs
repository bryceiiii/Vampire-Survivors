using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 浮动虚拟摇杆 — 手指触摸屏幕时在触摸位置出现，松手隐藏。
/// 挂在 UI Canvas 下的全屏透明面板上。
/// </summary>
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public static VirtualJoystick instance;

    [Header("引用")]
    [SerializeField] private RectTransform baseRect;
    [SerializeField] private RectTransform handleRect;

    [Header("运行时状态")]
    [SerializeField] private Vector2 _direction;
    public Vector2 Direction => _direction;
    public bool IsActive { get; private set; }

    private RectTransform myRect;
    private float radius;
    private int activeTouchId = -1;

    void Awake()
    {
        instance = this;
        myRect = GetComponent<RectTransform>();

        // 确保面板铺满 Canvas 以接收全屏触摸
        myRect.anchorMin = Vector2.zero;
        myRect.anchorMax = Vector2.one;
        myRect.offsetMin = Vector2.zero;
        myRect.offsetMax = Vector2.zero;

        // 自动查找子对象
        if (baseRect == null)
        {
            Transform t = transform.Find("JoystickBase");
            if (t != null) baseRect = t.GetComponent<RectTransform>();
        }
        if (handleRect == null && baseRect != null)
        {
            Transform t = baseRect.Find("JoystickHandle");
            if (t != null) handleRect = t.GetComponent<RectTransform>();
        }

        if (baseRect != null && handleRect != null)
        {
            radius = (baseRect.sizeDelta.x * 0.5f) - (handleRect.sizeDelta.x * 0.5f);
        }
        else
        {
            Debug.LogError("VirtualJoystick: 未找到底座或手柄 RectTransform！");
        }

        HideJoystick();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    void Update()
    {
        if (!IsActive) return;

        // 活动手指已释放则复位
        if (activeTouchId >= 0 && Input.touchCount > 0)
        {
            bool found = false;
            for (int i = 0; i < Input.touchCount; i++)
            {
                if (Input.GetTouch(i).fingerId == activeTouchId)
                {
                    found = true;
                    break;
                }
            }
            if (!found) ResetJoystick();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 将触摸屏幕坐标转换为面板内本地坐标，底座移到该位置
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            myRect, eventData.position, eventData.pressEventCamera, out localPos);

        baseRect.anchoredPosition = localPos;
        handleRect.anchoredPosition = Vector2.zero;
        baseRect.gameObject.SetActive(true);

        IsActive = true;
        activeTouchId = eventData.pointerId;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!IsActive) return;

        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            baseRect, eventData.position, eventData.pressEventCamera, out localPos);

        localPos = Vector2.ClampMagnitude(localPos, radius);
        handleRect.anchoredPosition = localPos;

        _direction = radius > 0.001f ? localPos / radius : Vector2.zero;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    private void ResetJoystick()
    {
        IsActive = false;
        activeTouchId = -1;
        _direction = Vector2.zero;
        HideJoystick();
    }

    private void HideJoystick()
    {
        if (baseRect != null) baseRect.gameObject.SetActive(false);
    }

    public static Vector2 GetMoveInput()
    {
        if (instance != null && instance.IsActive)
            return instance.Direction;
        return Vector2.zero;
    }
}
