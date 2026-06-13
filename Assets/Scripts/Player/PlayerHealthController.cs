using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthController : MonoBehaviour
{
    public static PlayerHealthController instance; //创建 PlayerHealthController 的单例。

    private void Awake()
    {
        instance = this; //设置instance to this script。
    }

    public float currentHealth, maxHealth; //当前 and 最大 生命值 of the 玩家。

    public Slider healthSlider; //The 生命值滑动条。
    public GameObject deathEffect; //The death 效果。

    void Start()
    {
        maxHealth = PlayerStatController.instance.health[0].value; //设置最大 生命值 to the 生命值 value。
        currentHealth = maxHealth; //设置当前 生命值 to the 最大 生命值 at the 开始 of the 游戏。

        healthSlider.maxValue = maxHealth; //设置最大 value of the 生命值滑动条 to the 最大 生命值。
        healthSlider.value = currentHealth; //设置value of the 生命值滑动条 to the 当前 生命值。
    }

    void Update()
    {
        //if(Input.GetKeyDown(KeyCode.Space)) // If the space key is pressed。
        //{。
        //TakeDamage(10f); // Take 10 伤害。
        //}。
    }

    public void TakeDamage(float damageToTake) //Take 伤害。
    {
        currentHealth -= damageToTake; //减少当前 生命值 by the 伤害。

        if(currentHealth <= 0) //如果当前 生命值 is less than or equal to 0。
        {
            gameObject.SetActive(false); //Deactivate the 玩家。
            LevelManager.instance.EndLevel(); //End the 等级。
            Instantiate(deathEffect, transform.position, transform.rotation); //Instantiate the death 效果。
            
            SFXManager.instance.PlaySFX(3); //播放音效。
        }

        healthSlider.value = currentHealth; //设置value of the 生命值滑动条 to the 当前 生命值。
    }
}