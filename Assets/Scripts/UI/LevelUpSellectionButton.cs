using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class LevelUpSellectionButton : MonoBehaviour
{
    

    public TMP_Text upgradeDescText, nameLevelText; //The 升级描述文本 and the 名称等级文本。

    public Image weaponIcon; //The 武器图标。
    private Weapon assignedWeapon; //The 已分配 武器。
    public void UpdateButtonDisplay(Weapon theWeapon) //更新 the 按钮显示。
    {
        if(theWeapon.gameObject.activeSelf == true) //如果武器 游戏 object is not 激活。
        {
            upgradeDescText.text = theWeapon.stats[theWeapon.weaponLevel].upgradeText; //设置升级描述文本 to the 武器 upgrade 文本。
            weaponIcon.sprite = theWeapon.icon; //设置武器图标 to the 武器图标。
            nameLevelText.text = theWeapon.name + " - 等级 " + theWeapon.weaponLevel; //设置名称等级文本 to the 武器 name and 等级。

        }
        else
        {
            upgradeDescText.text= "解锁 " + theWeapon.name; //设置升级描述文本 to unlock the 武器 name。
            weaponIcon.sprite = theWeapon.icon; //设置武器图标 to the 武器图标。
            nameLevelText.text= theWeapon.name; //设置名称等级文本 to the 武器 name and locked。
        }
        if (weaponIcon != null) weaponIcon.preserveAspect = true; // 卡面图标按原始长宽比缩放，避免非方形精灵被拉伸
        assignedWeapon = theWeapon; //设置已分配 武器 to the 武器。
    }
    public void SelectUpgrade() //Select the upgrade。
    {
        if(assignedWeapon != null) //如果已分配 武器 is not null。
        {
            if(assignedWeapon.gameObject.activeSelf == true) //如果已分配 武器 游戏 object is 激活。
            {
                assignedWeapon.LevelUp(); //等级 up the 武器。
            }
            else
            {
              PlayerController.instance.AddWeapon(assignedWeapon);
            }
            UIController.instance.levelUpPanel.SetActive(false); //设置升级面板 to false。
            Time.timeScale = 1f; //设置timescale to 1。
        }
    }
    //Start 在第一帧更新前调用。
    void Start()
    {
        
    }

    //Update 每帧调用一次。
    void Update()
    {
        
    }
   
}
