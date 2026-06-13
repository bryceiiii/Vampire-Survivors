using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinController : MonoBehaviour
{
    public static CoinController instance; //单例实例。

    public void Awake()
    {
        instance = this;
    }

    public int currentCoins;
    public CoinPickup coin;

    public void AddCoins(int coinsToAdd) //增加金币。
    {
        currentCoins += coinsToAdd; //累加金币。
        UIController.instance.UpdateCoins(); //刷新金币显示。
        SFXManager.instance.PlaySFXPitched(2); //播放音效。
    }
    public void DropCoin(Vector3 position, int value)
    {
        CoinPickup newCoin = Instantiate(coin, position + new Vector3(0.2f, 1f, 0f), Quaternion.identity);
        newCoin.coinAmount = value;
        newCoin.gameObject.SetActive(true);
    }
    public void SpendCoins(int coinsToSpend) //花费金币。
    {
        currentCoins -= coinsToSpend; //扣除金币。
        UIController.instance.UpdateCoins(); //刷新金币显示。
    }
    //在第一帧前调用一次。
    void Start()
    {
    }

    //每帧调用一次。
    void Update()
    {
    }
}