using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string firstLevelName;       //The first 等级 name。(游戏场景)
    public string characterSelectScene = "CharacterSelect"; //角色选择场景

    public void StartGame() //开始 the 游戏。
    {
        // 优先加载角色选择场景
        if (!string.IsNullOrEmpty(characterSelectScene))
        {
            SceneManager.LoadScene(characterSelectScene);
        }
        else
        {
            SceneManager.LoadScene(firstLevelName);
        }
    }

    public void StartGameDirect() //直接开始游戏(跳过选角色)
    {
        SceneManager.LoadScene(firstLevelName);
    }

    public void QuitGame() //退出 the 游戏。
    {
        Application.Quit(); //退出 the 游戏。
        Debug.Log("我要退出");
    }
}