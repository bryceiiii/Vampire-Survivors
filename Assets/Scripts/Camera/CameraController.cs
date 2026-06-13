using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform target; //The 目标 that the camera will follow。

    void Start()
    {
        target = FindObjectOfType<PlayerController>().transform; //Find the 玩家 and 设置 it as the 目标。
    }

    void LateUpdate() //LateUpdate 在所有 Update 函数调用后执行。
    {
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z); //将相机位置设置为目标位置。
    }
}