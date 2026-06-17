using UnityEngine;

/// <summary>
/// 金币持久化桥接器
/// 放在Main游戏场景中，将关卡中赚取的金币同步到 GameDataManager
/// </summary>
public class CoinPersistenceBridge : MonoBehaviour
{
    public static CoinPersistenceBridge instance;

    private int coinSnapshotAtStart;   // 进入关卡时的金币数
    private int coinsEarnedThisRun;   // 本局赚取的金币

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        // 记录进入关卡时的金币数
        if (GameDataManager.instance != null)
        {
            coinSnapshotAtStart = GameDataManager.instance.totalCoins;
        }

        // 确保 CoinController 的金币初始值与 GameDataManager 同步
        if (CoinController.instance != null && GameDataManager.instance != null)
        {
            CoinController.instance.currentCoins = GameDataManager.instance.totalCoins;
        }
    }

    private void Update()
    {
        // 实时同步：将CoinController的金币变化推送到GameDataManager
        if (CoinController.instance != null && GameDataManager.instance != null)
        {
            GameDataManager.instance.totalCoins = CoinController.instance.currentCoins;
        }
    }

    private void OnDestroy()
    {
        // 离开场景时保存
        if (GameDataManager.instance != null)
        {
            GameDataManager.instance.SaveGameData();
            Debug.Log($"[CoinPersistence] 保存金币: {GameDataManager.instance.totalCoins}");
        }
    }
}
