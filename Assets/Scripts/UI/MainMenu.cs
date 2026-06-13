using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string firstLevelName; //The first 等级 name。

    public void StartGame() //开始 the 游戏。
    {
        SceneManager.LoadScene(firstLevelName); //Load the first 等级。
    }

    public void QuitGame() //退出 the 游戏。
    {
        Application.Quit(); //退出 the 游戏。
        Debug.Log("我要退出");
    }
}