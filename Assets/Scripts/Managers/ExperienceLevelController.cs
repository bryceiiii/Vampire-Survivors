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
    public List<int> expLevels; //经验 levels。
    public int currentLevel = 1, levelCount = 100; //The 当前等级 of the 玩家。
    public List<Weapon> weaponsToUpgrade; // 已有武器的升级选项
    private List<WeaponDataSO> weaponsToAdd = new List<WeaponDataSO>(); // 新武器的选择选项
    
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
        Instantiate(pickup, position, Quaternion.identity).expValue = expValue; //Instantiate the 经验 at the 位置。
    }
    private void LevelUp()
    {
        currentExperience -= expLevels[currentLevel];
        currentLevel++;
        if (currentLevel >= expLevels.Count)
        {
            currentLevel = expLevels.Count - 1;
        }

        UIController.instance.levelUpPanel.SetActive(true);
        Time.timeScale = 0f;

        weaponsToUpgrade.Clear();
        weaponsToAdd.Clear();

        // 选项1: 从已有武器中随机选一个升级
        List<Weapon> candidateWeapons = new List<Weapon>();
        candidateWeapons.AddRange(PlayerController.instance.assignedWeapons);
        candidateWeapons.RemoveAll(w => w == null);
        candidateWeapons.RemoveAll(w => w.weaponLevel >= w.stats.Count - 1); // 满级排除

        if (candidateWeapons.Count > 0)
        {
            int selected = Random.Range(0, candidateWeapons.Count);
            weaponsToUpgrade.Add(candidateWeapons[selected]);
        }

        // 选项2+3: 如果还有武器空位，从剩余卡池随机选 WeaponDataSO
        if (PlayerController.instance.assignedWeapons.Count + PlayerController.instance.fullyLevelledWeapons.Count
            < PlayerController.instance.maxWeapons)
        {
            List<WeaponDataSO> pool = new List<WeaponDataSO>();
            pool.AddRange(PlayerController.instance.remainingPool);
            pool.RemoveAll(d => d == null);

            for (int i = weaponsToUpgrade.Count + weaponsToAdd.Count; i < 3; i++)
            {
                if (pool.Count == 0) break;
                int selected = Random.Range(0, pool.Count);
                weaponsToAdd.Add(pool[selected]);
                pool.RemoveAt(selected);
            }
        }

        // 填充按钮
        int buttonIndex = 0;
        foreach (var w in weaponsToUpgrade)
        {
            if (w == null) continue;
            UIController.instance.levelUpButtons[buttonIndex].UpdateButtonDisplay(w);
            UIController.instance.levelUpButtons[buttonIndex].gameObject.SetActive(true);
            buttonIndex++;
        }
        foreach (var d in weaponsToAdd)
        {
            if (d == null) continue;
            UIController.instance.levelUpButtons[buttonIndex].UpdateButtonDisplay(d);
            UIController.instance.levelUpButtons[buttonIndex].gameObject.SetActive(true);
            buttonIndex++;
        }
        for (int i = buttonIndex; i < UIController.instance.levelUpButtons.Length; i++)
        {
            UIController.instance.levelUpButtons[i].gameObject.SetActive(false);
        }

        PlayerStatController.instance.UpdateDisplay();
    }
}
