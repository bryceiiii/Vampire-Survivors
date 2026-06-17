using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 虚拟摇杆 — 手机端触控移动控制。
/// 将 JoystickBase 预制体放到 UI Canvas 下，底座子对象命名为 "JoystickBase"，手柄子对象命名为 "JoystickHandle"。
/// </summary>
public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public static VirtualJoystick instance;

    [Header("引用（从预制体子对象查找）")]
    [SerializeField] private RectTransform baseRect;
    [SerializeField] private RectTransform handleRect;

    [Header("运行时状态")]
    [SerializeField] private Vector2 _direction;
    public Vector2 Direction => _direction;
    public bool IsActive { get; private set; }

    private float radius;
    private int activeTouchId = -1;

    void Awake()
    {
        instance = this;

        // 如果未手动拖入引用，从子对象按名称查找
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
        IsActive = true;
        activeTouchId = eventData.pointerId;
        UpdateHandlePosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!IsActive) return;
        UpdateHandlePosition(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    private void UpdateHandlePosition(PointerEventData eventData)
    {
        if (baseRect == null || handleRect == null) return;

        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            baseRect, eventData.position, eventData.pressEventCamera, out localPos);

        localPos = Vector2.ClampMagnitude(localPos, radius);
        handleRect.anchoredPosition = localPos;

        _direction = localPos / radius;
    }

    private void ResetJoystick()
    {
        IsActive = false;
        activeTouchId = -1;
        _direction = Vector2.zero;
        if (handleRect != null)
        {
            handleRect.anchoredPosition = Vector2.zero;
        }
    }

    public static Vector2 GetMoveInput()
    {
        if (instance != null && instance.IsActive)
            return instance.Direction;
        return Vector2.zero;
    }
}
