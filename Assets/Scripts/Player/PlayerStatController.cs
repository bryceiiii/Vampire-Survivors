using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatController : MonoBehaviour
{
    public static PlayerStatController instance; //Singleton。
    public void Awake() //。
    {
        instance = this; //。
    }

    public List<PlayerStatValue> moveSpeed, health, pickupRange, maxWeapons; //玩家 stats。
    public int moveSpeedLevelCount, healthLevelCount, pickupRangeLevelCount;//The 等级总数 of 玩家 stats。
    public int moveSpeedLevel, healthLevel, pickupRangeLevel, maxWeaponsLevel; //The 等级 of 玩家 stats。
    //Start 在第一帧更新前调用。
    void Start()
    {
        for(int i=moveSpeed.Count - 1; i< moveSpeedLevelCount; i++) //The loop for the 移动速度。
        {
            moveSpeed.Add(new PlayerStatValue(moveSpeed[i].cost + moveSpeed[1].cost,moveSpeed[i].value + moveSpeed[1].value - moveSpeed[0].value)); //the cost and value of the 移动速度。
        }
        for(int i=health.Count - 1; i< healthLevelCount; i++) //The loop for the 移动速度。
        {
            health.Add(new PlayerStatValue(health[i].cost + health[1].cost,health[i].value + health[1].value - health[0].value)); //the cost and value of the 生命值。
        }
        for(int i=pickupRange.Count - 1; i< pickupRangeLevelCount; i++) //The loop for the 移动速度。
        {
            pickupRange.Add(new PlayerStatValue(pickupRange[i].cost + pickupRange[1].cost,pickupRange[i].value + pickupRange[1].value - pickupRange[0].value)); //the cost and value of the 拾取范围。
        }
    }

    //Update 每帧调用一次。
    void Update()
    {
        if(UIController.instance.levelUpPanel.activeSelf) //如果升级面板 is 激活。
        {
            UpdateDisplay();
        }
    }

    public void UpdateDisplay()
    {
        if (moveSpeedLevel < moveSpeed.Count - 1) //如果移动速度 等级 is less than the 数量。
        {
            UIController.instance.moveSpeedUpgradeDisplay.UpdateDisplay(moveSpeed[moveSpeedLevel + 1].cost, moveSpeed[moveSpeedLevel].value, moveSpeed[moveSpeedLevel+1].value); //更新 the display of the 移动速度。

        }
        else
        {
            UIController.instance.moveSpeedUpgradeDisplay.ShowMaxLevel(); //Show the 最大 等级。
        }
        if (healthLevel < health.Count - 1) //如果生命值 等级 is less than the 数量。
        {
            UIController.instance.healthUpgradeDisplay.UpdateDisplay(health[healthLevel + 1].cost, health[healthLevel].value, health[healthLevel+1].value); //更新 the display of the 移动速度。

        }
        else
        {
            UIController.instance.healthUpgradeDisplay.ShowMaxLevel(); //Show the 最大 等级。
        }
        if (pickupRangeLevel < pickupRange.Count - 1) //如果拾取范围 等级 is less than the 数量。
        {
            UIController.instance.pickupRangeUpgradeDisplay.UpdateDisplay(pickupRange[pickupRangeLevel + 1].cost, pickupRange[pickupRangeLevel].value, pickupRange[pickupRangeLevel+1].value); //更新 the display of the 移动速度。

        }
        else
        {
            UIController.instance.pickupRangeUpgradeDisplay.ShowMaxLevel(); //Show the 最大 等级。
        }
        if (maxWeaponsLevel < maxWeapons.Count - 1) //如果最大武器数 等级 is less than the 数量。
        {
            UIController.instance.maxWeaponsUpgradeDisplay.UpdateDisplay(maxWeapons[maxWeaponsLevel + 1].cost, maxWeapons[maxWeaponsLevel].value, maxWeapons[maxWeaponsLevel+1].value); //更新 the display of the 移动速度。

        }
        else
        {
            UIController.instance.maxWeaponsUpgradeDisplay.ShowMaxLevel(); //Show the 最大 等级。
        }
    }
    public void PurchaseMoveSpeed() //购买the 移动速度。
    {
       moveSpeedLevel++; //增加移动速度 等级。
       CoinController.instance.SpendCoins(moveSpeed[moveSpeedLevel].cost); //Spend the 金币。
       UpdateDisplay();
       PlayerController.instance.moveSpeed = moveSpeed[moveSpeedLevel].value; //设置玩家 移动速度。
    }
    public void PurchaseHealth() //购买the 生命值。
    {
        healthLevel++; //增加生命值 等级。
        CoinController.instance.SpendCoins(health[healthLevel].cost); //Spend the 金币。
        UpdateDisplay();
        PlayerHealthController.instance.maxHealth = health[healthLevel].value; //设置玩家 生命值。
        PlayerHealthController.instance.currentHealth +=
            health[healthLevel].value - health[healthLevel - 1].value; //设置玩家 生命值。
    }
    public void PurchasePickupRange() //购买the 拾取范围。
    {
        pickupRangeLevel++; //增加拾取范围 等级。
        CoinController.instance.SpendCoins(pickupRange[pickupRangeLevel].cost); //Spend the 金币。
        UpdateDisplay();
        PlayerController.instance.pickupRange = pickupRange[pickupRangeLevel].value; //设置玩家 拾取范围。
    }
    public void PurchaseMaxWeapons() //购买the 最大武器数。
    {
        maxWeaponsLevel++; //增加最大武器数 等级。
        CoinController.instance.SpendCoins(maxWeapons[maxWeaponsLevel].cost); //Spend the 金币。
        UpdateDisplay();
        PlayerController.instance.maxWeapons = Mathf.RoundToInt(maxWeapons[maxWeaponsLevel].value); //设置玩家 最大武器数。
    }
}
[System.Serializable] //This attribute allows the class to be serialized。
public class PlayerStatValue //The class for 玩家 stats。
{
    public int cost; //The cost of the stat。
    public float value; //The value of the stat。
    public PlayerStatValue(int newCost, float newValue) //The constructor of the class。
    {
        cost = newCost; //The cost of the stat。
        value = newValue; //The value of the stat。
    }
}
