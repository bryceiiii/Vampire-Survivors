using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class LevelUpSellectionButton : MonoBehaviour
{
    public TMP_Text upgradeDescText, nameLevelText;
    public Image weaponIcon;

    private Weapon assignedWeapon;
    private WeaponDataSO assignedWeaponData;

    /// <summary>显示已有武器的升级信息</summary>
    public void UpdateButtonDisplay(Weapon theWeapon)
    {
        if (theWeapon == null) return;

        if (theWeapon.gameObject.activeSelf == true)
        {
            upgradeDescText.text = theWeapon.stats[theWeapon.weaponLevel].upgradeText;
            weaponIcon.sprite = theWeapon.icon;
            nameLevelText.text = theWeapon.name + " - Lv " + theWeapon.weaponLevel;
        }
        else
        {
            upgradeDescText.text = "Unlock " + theWeapon.name;
            weaponIcon.sprite = theWeapon.icon;
            nameLevelText.text = theWeapon.name;
        }
        assignedWeapon = theWeapon;
        assignedWeaponData = null;
    }

    /// <summary>显示新武器的选择信息（初始选择 / 从卡池选新武器）</summary>
    public void UpdateButtonDisplay(WeaponDataSO data)
    {
        if (data == null) return;

        weaponIcon.sprite = data.icon;
        nameLevelText.text = data.weaponName;
        upgradeDescText.text = data.description;
        assignedWeaponData = data;
        assignedWeapon = null;
    }

    public void SelectUpgrade()
    {
        if (assignedWeapon != null)
        {
            if (assignedWeapon.gameObject.activeSelf == true)
            {
                assignedWeapon.LevelUp();
            }
            else
            {
                PlayerController.instance.AddWeaponInstance(assignedWeapon);
            }
        }
        else if (assignedWeaponData != null)
        {
            PlayerController.instance.AddWeapon(assignedWeaponData);
        }

        UIController.instance.levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
