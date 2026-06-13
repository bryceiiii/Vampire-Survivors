using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowWeapon : MonoBehaviour
{
    public float throwPower; //The power of the throw。
    public Rigidbody2D theRB; //The rigidbody of the 武器。
    public float rotateSpeed; //The 速度 of rotation。
    //Start 在第一帧更新前调用。
    void Start()
    {
        theRB.velocity = new Vector2(Random.Range(-throwPower,throwPower), throwPower); //设置velocity of the rigidbody。
    }

    //Update 每帧调用一次。
    void Update()
    {
        transform.rotation = Quaternion.Euler(0f,0f,transform.rotation.eulerAngles.z + (rotateSpeed * 360f * Time.deltaTime * Mathf.Sign(theRB.velocity.x))); //Rotate the 武器。
    }
}
