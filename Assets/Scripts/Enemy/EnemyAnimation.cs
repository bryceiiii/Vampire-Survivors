using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    public Transform sprite; //The 精灵 object。
    public float speed; //The 速度 at which the 精灵 rotates。
    public float minSize, maxSize; //The 最小 and 最大 size of the 精灵。
    private float activeSize; //The size of the 精灵。

    void Start()
    {
        activeSize = maxSize; //设置激活 size to the 最大 size。

        speed = speed * Random.Range(.75f, 1.25f); //Randomize the 速度。
    }

    void Update()
    {
        sprite.localScale = Vector3.MoveTowards(sprite.localScale, Vector3.one * activeSize, speed * Time.deltaTime); //Change the size of the 精灵。

        if(sprite.localScale.x == activeSize) //如果精灵 has reached the 激活 size。
        {
            if(activeSize == maxSize) //如果激活 size is the 最大 size。
            {
                activeSize = minSize; //设置激活 size to the 最小 size。
            }
            else //如果激活 size is the 最小 size。
            {
                activeSize = maxSize; //设置激活 size to the 最大 size。
            }
        }
    }
}