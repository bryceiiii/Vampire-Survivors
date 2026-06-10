using UnityEngine;

public class Camera2DAdapt : MonoBehaviour
{
    // 参考分辨率宽高
    private float refWidth = 1080f;
    private float refHeight = 1920f;
    private Camera mainCam;

    void Start()
    {
        mainCam = GetComponent<Camera>();
        AdaptCamera();
    }

    void AdaptCamera()
    {
        // 当前屏幕比例 & 参考比例
        float curRatio = (float)Screen.width / Screen.height;
        float refRatio = refWidth / refHeight;

        // 基于高度适配（竖屏）
        if (curRatio > refRatio)
        {
            mainCam.orthographicSize = mainCam.orthographicSize * (curRatio / refRatio);
        }
    }
}