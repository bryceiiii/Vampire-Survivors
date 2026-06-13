using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageNumberController : MonoBehaviour
{
    public static DamageNumberController instance; //The instance of the 伤害数字 controller。

    private void Awake() //当the script is loaded。
    {
        instance = this; //设置instance to this。
    }

    public DamageNumber numberToSpawn; //The 伤害数字 to 生成。
    public Transform numberCanvas; //The canvas to 生成 the 伤害数字 on。

    private List<DamageNumber> numberPool = new List<DamageNumber>(); //The pool of 伤害 numbers。

    void Start()
    {

    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.U)) //如果U key is pressed。
        {
            SpawnDamage(57f, new Vector3(4, 3, 0)); //生成伤害。
        }
    }

    public void SpawnDamage(float damageAmount, Vector3 location) //生成 伤害。
    {
        int rounded = Mathf.RoundToInt(damageAmount); //Round the 伤害量。

        //DamageNumber newDamage = Instantiate(numberToSpawn, location, Quaternion.identity, numberCanvas); // Instantiate the 伤害数字。

        DamageNumber newDamage = GetFromPool(); //Get the 伤害数字 from the pool。

        newDamage.Setup(rounded); //Setup the 伤害数字。
        newDamage.gameObject.SetActive(true); //设置伤害数字 to 激活。

        newDamage.transform.position = location; //设置位置 of the 伤害数字。
    }

    public DamageNumber GetFromPool() //获取a 伤害数字 from the pool。
    {
        DamageNumber numberToOutput = null; //The 伤害数字 to output。

        if(numberPool.Count == 0) //如果pool is empty。
        {
            numberToOutput = Instantiate(numberToSpawn, numberCanvas); //Instantiate a new 伤害数字。
        }
        else //如果pool is not empty。
        {
            numberToOutput = numberPool[0]; //设置伤害数字 to the first number in the pool。
            numberPool.RemoveAt(0); //Remove the first number from the pool。
        }

        return numberToOutput; //Return the 伤害数字。
    }

    public void PlaceInPool(DamageNumber numberToPlace) //Place a 伤害数字 in the pool。
    {
        numberToPlace.gameObject.SetActive(false); //设置伤害数字 to 禁用。
        numberPool.Add(numberToPlace); //将伤害数字 to the pool。
    }
}