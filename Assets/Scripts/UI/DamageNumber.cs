using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    public TMP_Text damageText; //The 文本 component of the 伤害数字。
    public float lifeTime; //The lifetime of the 伤害数字。
    private float lifeCounter; //The 计数器 for the lifetime。
    public float floatSpeed = 1f; //The 速度 at which the 伤害数字 floats。

    void Update()
    {
        if(lifeCounter > 0) //如果生命计数器 is greater than 0。
        {
            lifeCounter -= Time.deltaTime; //减少生命计数器。
            if(lifeCounter <= 0) //如果生命计数器 is less than or equal to 0。
            {
                    //销毁(gameObject); // 销毁 the 伤害数字。

                    DamageNumberController.instance.PlaceInPool(this); //Place the 伤害数字 in the pool。
            }
        }

        //if(Input.GetKeyDown(KeyCode.U)) // If the U key is pressed。
        //{。
        //Setup(45); // Setup the 伤害数字。
        //}。

        transform.position += Vector3.up * floatSpeed * Time.deltaTime; //Move the 伤害数字 up。
    }

    public void Setup(int damageDisplay) //Setup the 伤害数字。
    {
        lifeCounter = lifeTime; //设置生命计数器 to the lifetime。

        damageText.text = damageDisplay.ToString(); //设置文本 of the 伤害数字 to the 伤害 display。
    }
}