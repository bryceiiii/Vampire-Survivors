using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyToSpawn; //The 敌人预制体。
    public float timeToSpawn; //The 速率 at which the enemies 生成。
    private float spawnCounter; //The 计数器 for the 生成时间。
    public Transform minSpawn, maxSpawn; //The 最小 and 最大 生成位置。
    private Transform target; //The 目标 that the 敌人 will follow。
    private float despawnDistance; //The distance at which the 敌人 will despawn。
    private List<GameObject> spawnedEnemies = new List<GameObject>(); //生成敌人。
    public int checkPerFrame; //The number of enemies to check per frame。
    private int enemyToCheck; //The 敌人 to check。
    public List<WaveInfo> waves; //波次。
    private int currentWave; //The 当前 波次。
    private float waveCounter; //The 计数器 for the 波次。

    void Start()
    {
        //spawnCounter = timeToSpawn; // 设置 the 生成计数器 to the 生成时间。

        target = PlayerHealthController.instance.transform; //Find the 玩家 and 设置 it as the 目标。

        despawnDistance = Vector3.Distance(transform.position, maxSpawn.position) + 4f; //设置消失距离 to the distance between the spawner and the 最大 生成 位置 plus 4。

        currentWave = -1; //设置当前 波次 to -1。
        GoToNextWave(); //Go to the next 波次。
    }

    void Update()
    {
        //spawnCounter -= 时间.deltaTime; // 减少 the 生成计数器。
        //if(spawnCounter <= 0) // If the 生成计数器 is less than or equal to 0。
        //{。
        //spawnCounter = timeToSpawn; // 重置 the 生成计数器。

        ////Instantiate(enemyToSpawn, transform.位置, transform.rotation); // 生成 the 敌人 at the spawner's 位置 and rotation。

        //GameObject newEnemy = Instantiate(enemyToSpawn, SelectSpawnPoint(), transform.rotation); // 生成 the 敌人 at the 选择 生成点 and rotation。

        //spawnedEnemies.Add(newEnemy); // Add the new 敌人 to the 列表 of 生成敌人。
        //}。

        if(PlayerHealthController.instance.gameObject.activeSelf) //如果玩家 is 激活。
        {
            if(currentWave < waves.Count) //如果当前 波次 is less than the number of 波次。
            {
                waveCounter -= Time.deltaTime; //减少波次计数器。
                if(waveCounter <= 0) //如果波次计数器 is less than or equal to 0。
                {
                    GoToNextWave(); //Go to the next 波次。
                }
                spawnCounter -= Time.deltaTime; //减少生成计数器。
                if(spawnCounter <= 0) //如果生成计数器 is less than or equal to 0。
                {
                    spawnCounter = waves[currentWave].timeBetweenSpawns; //重置 the 生成计数器。

                    GameObject newEnemy = Instantiate(waves[currentWave].enemyToSpawn, SelectSpawnPoint(), Quaternion.identity); //生成the 敌人 at the 选择 生成点 and Quaternion。

                    spawnedEnemies.Add(newEnemy); //将new 敌人 to the 列表 of 生成敌人。
                }
            }
        }

        transform.position = target.position; //Move the spawner to the 玩家's 位置。

        int checkTarget = enemyToCheck + checkPerFrame; //设置check 目标 to the 敌人 to check plus the check per frame。

        while(enemyToCheck < checkTarget) //While the 敌人 to check is less than the check 目标。
        {
            if(enemyToCheck < spawnedEnemies.Count) //如果敌人 to check is less than the number of 生成敌人。
            {
                if(spawnedEnemies[enemyToCheck] != null) //如果敌人 to check is not null。
                {
                    if(Vector3.Distance(transform.position, spawnedEnemies[enemyToCheck].transform.position) > despawnDistance) //如果distance between the spawner and the 敌人 is greater than the 消失距离。
                    {
                        Destroy(spawnedEnemies[enemyToCheck]); //销毁the 敌人。
                        spawnedEnemies.RemoveAt(enemyToCheck); //Remove the 敌人 from the 列表 of 生成敌人。
                        checkTarget--; //减少check 目标。
                    }
                    else //如果distance between the spawner and the 敌人 is less than or equal to the 消失距离。
                    {
                        enemyToCheck++; //增加敌人 to check。
                    }
                }
                else //如果敌人 to check is null。
                {
                    spawnedEnemies.RemoveAt(enemyToCheck); //Remove the 敌人 from the 列表 of 生成敌人。
                    checkTarget--; //减少check 目标。
                }
            }
            else //如果敌人 to check is greater than or equal to the number of 生成敌人。
            {
                enemyToCheck = 0; //设置敌人 to check to 0。
                checkTarget = 0; //设置check 目标 to 0。
            }
        }
    }

    public Vector3 SelectSpawnPoint()
    {
        Vector3 spawnPoint = Vector3.zero; //The 生成点。

        bool spawnVerticalEdge = Random.Range(0f, 1f) > .5f; //Randomly select if the 生成点 is on the vertical edge。

        if(spawnVerticalEdge) //如果生成点 is on the vertical edge。
        {
            spawnPoint.y = Random.Range(minSpawn.position.y, maxSpawn.position.y); //设置y 位置 to a 随机值 between the 最小 and 最大 生成位置。

            if(Random.Range(0f, 1f) > .5f) //如果随机值 is greater than .5。
            {
                spawnPoint.x = maxSpawn.position.x; //设置x 位置 to the 最大 生成 位置。
            }
            else //如果随机值 is less than or equal to .5。
            {
                spawnPoint.x = minSpawn.position.x; //设置x 位置 to the 最小 生成 位置。
            }
        }
        else
        {
            spawnPoint.x = Random.Range(minSpawn.position.x, maxSpawn.position.x); //设置y 位置 to a 随机值 between the 最小 and 最大 生成位置。

            if(Random.Range(0f, 1f) > .5f) //如果随机值 is greater than .5。
            {
                spawnPoint.y = maxSpawn.position.y; //设置x 位置 to the 最大 生成 位置。
            }
            else //如果随机值 is less than or equal to .5。
            {
                spawnPoint.y = minSpawn.position.y; //设置x 位置 to the 最小 生成 位置。
            }
        }
        return spawnPoint; //Return the 生成点。
    }

    public void GoToNextWave() //Go to the next 波次。
    {
        currentWave++; //增加当前 波次。

        if(currentWave >= waves.Count) //如果当前 波次 is less than the number of 波次。
        {
            currentWave = waves.Count - 1; //设置当前 波次 to the last 波次。
        }

        waveCounter = waves[currentWave].waveLength; //设置波次计数器 to the 波次 length。
        spawnCounter = waves[currentWave].timeBetweenSpawns; //设置生成计数器 to the 时间 between 生成。
    }
}

[System.Serializable] //Make the class serializable。
public class WaveInfo //The 波次 information。
{
    public GameObject enemyToSpawn; //The 敌人 to 生成。
    public float waveLength =10f; //The length of the 波次。
    public float timeBetweenSpawns = 1f; //The 时间 between 生成。
}