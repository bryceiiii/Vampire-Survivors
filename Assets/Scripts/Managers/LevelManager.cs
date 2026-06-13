using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance; //Singleton。
    public void Awake() //。
    {
        instance = this; //。
    }
    private bool gameActive; //The 游戏 is 激活。

    public float timer;
    public float waitToShowEndScreen = 1f;
    //Start 在第一帧更新前调用。
    void Start()
    {
        gameActive = true; //The 游戏 is 激活。
    }

    //Update 每帧调用一次。
    void Update()
    {
        if (gameActive) //如果游戏 is 激活。
        {
            timer += Time.deltaTime; //将时间。
            UIController.instance.UpdateTimer(timer); //更新 the timer。
        }
    }
    public void EndLevel() //End the 等级。
    {
        gameActive = false; //The 游戏 is not 激活。
        StartCoroutine(EndLevelCo()); //开始 the coroutine。

    }
    
    IEnumerator EndLevelCo() //Coroutine to end the 等级。
    {
        yield return new WaitForSeconds(waitToShowEndScreen); //Wait for 1 second。
        float minutes = Mathf.FloorToInt(timer / 60); //The minutes。
        float seconds = Mathf.FloorToInt(timer % 60); //The seconds。
        UIController.instance.endTimeText.text = minutes.ToString() + " 分钟 " + seconds.ToString("00" + " 秒"); //设置结束时间文本。
        UIController.instance.levelEndScreen.SetActive(true); //设置结束面板 to 激活。
    }
}
