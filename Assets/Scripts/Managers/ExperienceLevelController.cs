using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class ExperienceLevelController : MonoBehaviour
{
    public static ExperienceLevelController instance; //创建 ExperienceLevelController 的单例实例。
    public void Awake()
    {
        instance = this; //将实例设置为当前对象。
    }

    public int currentExperience; //The 当前经验 of the 玩家。

    public ExpPickup pickup; //The 经验 pickup。
    public GameObject expDropEffect; //经验球掉落时播放的独立特效 prefab。
    public List<int> expLevels; //经验 levels。
    public int currentLevel = 1, levelCount = 100; //The 当前等级 of the 玩家。
    public List<Weapon> weaponsToUpgrade; //weapons to upgrade。
    
    //Start 在第一帧更新前调用。
    void Start()
    {
        while (expLevels.Count < levelCount)    //While the 经验 levels are less than the 等级总数。
        {
            expLevels.Add(Mathf.CeilToInt(expLevels[expLevels.Count-1]*1.1f)); //将经验 levels to the 列表。
        }
    }

    //Update 每帧调用一次。
    void Update()
    {
        
    }

    public void GetExp(int amountToGet) //获取经验。
    {
        currentExperience += amountToGet; //将数量 to the 当前经验。
        if(currentExperience >= expLevels[currentLevel]) //如果当前经验 is greater than or equal to the 经验 levels。
        {
            LevelUp(); //等级 up the 玩家。
        }
        UIController.instance.UpdateExperience(currentExperience, expLevels[currentLevel], currentLevel); //更新 the 经验。
        SFXManager.instance.PlaySFXPitched(2); //播放音效。
    }

    public void SpawnExp(Vector3 position, int expValue) //生成 经验 into the world。
    {
        if (expDropEffect != null)
        {
            Instantiate(expDropEffect, position, Quaternion.identity); //先播放独立的经验掉落动画。
        }

        Instantiate(pickup, position, Quaternion.identity).expValue = expValue; //Instantiate the 经验 at the 位置。
    }
    private void LevelUp() //等级 up the 玩家。
    {
        currentExperience -= expLevels[currentLevel]; //Subtract the 经验 levels from the 当前经验。
        currentLevel++; //增加当前等级。
        if(currentLevel >= expLevels.Count) //如果当前等级 is greater than or equal to the 等级总数。
        {
            currentLevel = expLevels.Count-1; //设置当前等级 to the 等级总数。
        }
        //PlayerController.instance.activeWeapon.LevelUp(); // 等级 up the 玩家's 武器。
        UIController.instance.levelUpPanel.SetActive(true); //设置升级面板 to 激活。
        Time.timeScale = 0f; //设置时间缩放 to 0。
        //UIController.instance.levelUpButtons[1].UpdateButtonDisplay(PlayerController.instance.activeWeapon); // 更新 the 按钮显示。
        //UIController.instance.levelUpButtons[1].UpdateButtonDisplay(PlayerController.instance.unassignedWeapons[0]); // 更新 the 按钮显示。
       //UIController.instance.levelUpButtons[2].UpdateButtonDisplay(PlayerController.instance.unassignedWeapons[1]); // 更新 the 按钮显示。
       
       weaponsToUpgrade.Clear(); //Clear the Weapons from the 列表。
       List<Weapon> availableWeapons = new List<Weapon>(); //Create a new 列表 of 可用武器。
       availableWeapons.AddRange(PlayerController.instance.assignedWeapons); //将已分配武器 to the 可用武器。

       if (availableWeapons.Count > 0)
       {
           int selected = Random.Range(0, availableWeapons.Count); //Select a 随机 武器。
           weaponsToUpgrade.Add(availableWeapons[selected]); //将武器 to the 列表。
           availableWeapons.RemoveAt(selected); //Remove the 武器 from the 列表。
       }
       if(PlayerController.instance.assignedWeapons.Count + PlayerController.instance.fullyLevelledWeapons.Count < PlayerController.instance.maxWeapons) //如果未分配武器 数量 is less than the 最大 weapons。
       {
           availableWeapons.AddRange(PlayerController.instance.unassignedWeapons); //将未分配武器 to the 可用武器。
       }
       for(int i = weaponsToUpgrade.Count; i<3; i++) //对于每个武器 to upgrade。
       {
           if (availableWeapons.Count > 0) //如果可用武器 数量 is greater than 0。
           {
               int selected = Random.Range(0, availableWeapons.Count); //Select a 随机 武器。
               weaponsToUpgrade.Add(availableWeapons[selected]); //将武器 to the 列表。
               availableWeapons.RemoveAt(selected); //Remove the 武器 from the 列表。
           }
       }
       for (int i =0; i < weaponsToUpgrade.Count; i++) //对于每个武器 to upgrade。
       {
           UIController.instance.levelUpButtons[i].UpdateButtonDisplay(weaponsToUpgrade[i]); //更新 the 按钮显示。
       }

       for (int i = 0; i < UIController.instance.levelUpButtons.Length; i++) //对于每个按钮 in the 升级按钮。
       {
           if (i < weaponsToUpgrade.Count) //如果按钮 is less than the weapons to upgrade 数量。
           {
               UIController.instance.levelUpButtons[i].gameObject.SetActive(true); //设置按钮 to 激活。
           }
           else //如果按钮 is not less than the weapons to upgrade 数量。
           {
               UIController.instance.levelUpButtons[i].gameObject.SetActive(false); //设置按钮 to 禁用。
           }
       }
       PlayerStatController.instance.UpdateDisplay(); //更新 the display。
    }
}
