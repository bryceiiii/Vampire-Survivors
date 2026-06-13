using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance; //创建 PlayerController 的单例实例。
    public void Awake()
    {
        instance = this; //将实例设置为当前对象。
    }
    public float moveSpeed; //The 速度 at which the 玩家 moves。

    public Animator anim; //The animator component。
    public float pickupRange = 1.5f; //The 范围 of the attack。
    //public 武器 activeWeapon; // The 当前武器。
    public List<Weapon> unassignedWeapons, assignedWeapons; //未分配 and 已分配武器。
    public int maxWeapons = 3; //The 最大 number of weapons。
    [HideInInspector]
    public List<Weapon> fullyLevelledWeapons = new List<Weapon>(); //完全升级武器。

    void Start()
    {
        if(assignedWeapons.Count == 0) //如果已分配武器 数量 is 0。
        {        
            AddWeapon(Random.Range(0, unassignedWeapons.Count)); //Add a 随机 武器。

        }
        moveSpeed = PlayerStatController.instance.moveSpeed[0].value; //设置移动速度 to the 玩家 stat controller 移动速度。
        pickupRange = PlayerStatController.instance.pickupRange[0].value; //设置拾取范围 to the 玩家 stat controller 拾取范围。
        maxWeapons = Mathf.RoundToInt(PlayerStatController.instance.maxWeapons[0].value); //设置最大武器数 to the 玩家 stat controller 最大武器数。
    }

    void Update()
    {
        Vector3 moveInput = new Vector3(0f, 0f, 0f); //Create a new vector to store the input。
        moveInput.x = Input.GetAxisRaw("Horizontal"); //Get the horizontal input。
        moveInput.y = Input.GetAxisRaw("Vertical"); //Get the vertical input。

        //Debug.Log(moveInput);。

        moveInput.Normalize(); //Normalize the vector so that the 玩家 moves at the same 速度 in all directions。

        transform.position += moveInput * moveSpeed * Time.deltaTime; //Move the 玩家 in the direction of the input。

        if(moveInput != Vector3.zero) //如果玩家 is moving。
        {
            anim.SetBool("isMoving", true); //设置isMoving parameter in the animator to true。
        }
        else //如果玩家 is not moving。
        {
            anim.SetBool("isMoving", false); //设置isMoving parameter in the animator to false。
        }
    }
    public void AddWeapon(int weaponNumber) //Add a 武器。
    {
        if (weaponNumber < unassignedWeapons.Count) //如果武器 number is less than the 未分配武器 数量。
        {
            assignedWeapons.Add(unassignedWeapons[weaponNumber]); //将武器 to the 已分配武器。
            unassignedWeapons[weaponNumber].gameObject.SetActive(true); //设置武器 to 激活。
            unassignedWeapons.RemoveAt(weaponNumber); //Remove the 武器 from the 未分配武器。
        }
    }
    public void AddWeapon(Weapon weaponToAdd) //Add the 武器。
    {
        weaponToAdd.gameObject.SetActive(true); //设置武器 to 激活。
        assignedWeapons.Add(weaponToAdd); //将武器 to the 已分配武器。
        unassignedWeapons.Remove(weaponToAdd); //Remove the 武器 from the 未分配武器。
    }
}