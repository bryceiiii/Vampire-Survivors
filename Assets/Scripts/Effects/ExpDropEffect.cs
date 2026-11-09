using UnityEngine;

/// <summary>经验球掉落特效：播放一次独立的 ExpDrop 帧动画，结束后自动销毁。</summary>
public class ExpDropEffect : MonoBehaviour
{
    [Tooltip("特效存活时间，通常略长于动画长度。")]
    public float lifetime = 0.6f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
