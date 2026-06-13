using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerStatUpgradeDisplay : MonoBehaviour
{
    public TMP_Text valueText, costText; //The 文本 for the value and cost。
    public GameObject upgradeButton; //The upgrade 按钮。

    public void UpdateDisplay(int cost, float oldValue, float newValue)
    {
        
        valueText.text= "数值：" + oldValue.ToString("F1") + "-> " + newValue.ToString("F1"); //设置value 文本 to the old and new value。
        costText.text = "花费：" + cost; //设置cost 文本 to the cost。
        if(cost <= CoinController.instance.currentCoins) //如果cost is less than or equal to the 当前 金币。
        {
            upgradeButton.SetActive(true); //设置upgrade 按钮 to 激活。
        }
        else
        {
            upgradeButton.SetActive(false); //设置upgrade 按钮 to false。
        }
        
    }
    public void ShowMaxLevel() //Show the 最大 等级。
    {
        valueText.text = "最高等级"; //设置value 文本 to 最大 等级。
        costText.text = "最高等级"; //设置cost 文本 to empty。
        upgradeButton.SetActive(false); //设置upgrade 按钮 to false。
    }
}
