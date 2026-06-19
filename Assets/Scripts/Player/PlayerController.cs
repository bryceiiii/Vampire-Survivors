using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    public void Awake()
    {
        instance = this;
    }

    public float moveSpeed;
    public Animator anim;
    public float pickupRange = 1.5f;

    [Header("Weapon Pool (new)")]
    [Tooltip("该角色的武器卡池，拖入 WeaponDataSO 资产")]
    public List<WeaponDataSO> weaponPool = new List<WeaponDataSO>();

    [HideInInspector]
    public List<WeaponDataSO> remainingPool = new List<WeaponDataSO>(); // 运行时：还未被选的武器

    public List<Weapon> assignedWeapons = new List<Weapon>();
    public int maxWeapons = 3;

    [HideInInspector]
    public List<Weapon> fullyLevelledWeapons = new List<Weapon>();

    private CharacterStatus status;

    void Start()
    {
        status = GetComponent<CharacterStatus>();
        if (status == null)
            status = gameObject.AddComponent<CharacterStatus>();

        moveSpeed = PlayerStatController.instance.moveSpeed[0].value;
        pickupRange = PlayerStatController.instance.pickupRange[0].value;
        maxWeapons = Mathf.RoundToInt(PlayerStatController.instance.maxWeapons[0].value);

        // 初始化剩余卡池（从 weaponPool 复制）
        remainingPool.Clear();
        foreach (var data in weaponPool)
            if (data != null) remainingPool.Add(data);

        if (assignedWeapons.Count == 0)
        {
            UIController.instance.ShowInitialWeaponSelect();
        }
    }

    [HideInInspector] public Vector3 lastMoveDirection;

    void Update()
    {
        Vector3 moveInput = new Vector3(0f, 0f, 0f);

        Vector2 joystickInput = VirtualJoystick.GetMoveInput();
        if (joystickInput != Vector2.zero)
        {
            moveInput.x = joystickInput.x;
            moveInput.y = joystickInput.y;
        }
        else
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
            moveInput.Normalize();
        }

        transform.position += moveInput * moveSpeed * Time.deltaTime;

        if (moveInput != Vector3.zero)
        {
            lastMoveDirection = moveInput;
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }

    /// <summary>从 WeaponDataSO 实例化并装备武器</summary>
    public void AddWeapon(WeaponDataSO data)
    {
        if (data == null || data.weaponPrefab == null) return;

        Weapon instance = Instantiate(data.weaponPrefab, transform);
        instance.weaponData = data;
        instance.OnEquip(status);
        assignedWeapons.Add(instance);
        remainingPool.Remove(data);

        // 尝试激活武器上的 SpriteRenderer / 粒子等
        instance.gameObject.SetActive(true);
    }

    /// <summary>兼容旧接口：直接添加已存在的 Weapon 实例</summary>
    public void AddWeaponInstance(Weapon weapon)
    {
        if (weapon == null) return;
        weapon.gameObject.SetActive(true);
        weapon.OnEquip(status);
        assignedWeapons.Add(weapon);
    }

    public CharacterStatus GetStatus() => status;
}
