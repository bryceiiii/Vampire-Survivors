using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpPickup : MonoBehaviour
{
    public int expValue; //The value of the 经验。
    private bool movingToPlayer; //Whether the 经验 should move to the 玩家。

    public float moveSpeed; //The 速度 at which the 经验 moves。
    public float timeBetweenChecks; //The 时间 between checks for the 玩家。

    private float checkCounter; //The 计数器 for the checks。

    private PlayerController player; //The variable to keep track of the 玩家。
    //Start 在第一帧更新前调用。
    void Start()
    {
        player = PlayerHealthController.instance.GetComponent<PlayerController>(); //获取玩家控制器。
    }

    //Update 每帧调用一次。
    void Update()
    {
        if (movingToPlayer) //如果经验 is moving to the 玩家。
        {
            transform.position = Vector3.MoveTowards(transform.position, PlayerHealthController.instance.transform.position, moveSpeed * Time.deltaTime); //Move the 经验 towards the 玩家。
        }
        else
        {
            checkCounter -= Time.deltaTime; //Decrement the 检查计数器。
            if (checkCounter <= 0f) //如果检查计数器 is less than or equal to 0。
            {
                checkCounter = timeBetweenChecks; //重置 the 检查计数器。
                if (Vector3.Distance(transform.position, player.transform.position) < player.pickupRange) //如果distance between the 经验 and the 玩家 is less than the 拾取范围。
                {
                    movingToPlayer = true; //设置movingToPlayer to true。
                    moveSpeed += player.moveSpeed; //将玩家's 移动速度 to the 经验's 移动速度。
                }
            }
        }
    }

    public void OnTriggerEnter2D(Collider2D collision) //当the 经验 碰撞 with the 玩家。
    {
        if (collision.tag == "Player") //如果玩家 碰撞 with the 经验。
        {
            ExperienceLevelController.instance.GetExp(expValue); //Get the 经验。
            Destroy(gameObject); //销毁the 经验。
        }
    }
}
