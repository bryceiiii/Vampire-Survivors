using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float moveSpeed; //The 移动速度 of the projectile。
   

    //Update 每帧调用一次。
    void Update()
    {
        transform.position += transform.up * moveSpeed * Time.deltaTime; //Move the projectile。
    }
}
