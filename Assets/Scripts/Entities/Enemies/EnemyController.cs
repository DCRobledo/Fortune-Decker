using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyController : MonoBehaviour
{
    public static EnemyController instance;

    private GameObject[] spawnAreas;
    private GameObject enemiesContainer;
    private List<GameObject> enemyGOList = new List<GameObject>();
    private float secondsSinceLastSpawnCall = 0;

    [SerializeField] [Range(1, 20)]
    private int spawnCallsPerSecond;

    private void Awake() 
    {
        instance = this;
    }

    void Start()
    {
        this.enemiesContainer = GameObject.Find("enemies");
        spawnAreas = GameObject.FindGameObjectsWithTag("SpawnArea");
    }

    void Update()
    {
        secondsSinceLastSpawnCall += Time.deltaTime;
        if (secondsSinceLastSpawnCall > 1 / spawnCallsPerSecond)
        {
            SpawnEnemies();
            secondsSinceLastSpawnCall = 0;
        }
    }

    private void SpawnEnemies()
    {
        foreach (EnemySO enemy in EnemyRepository.instance.GetEnemiesAvailableAtLevel(PlayerController.instance.GetPlayerLevel()))
        {
            if(!TrySpawnEnemy(enemy)) continue;
            Debug.Log("EnemySpawn success after try");
            Vector2 spawnPosition = GenerateSpawnPosition();
            if (spawnPosition == Vector2.zero) continue;
            Debug.Log("EnemySpawn position found");

            GameObject enemyGO = ObjectPoolController.instance.GetPool(ObjectPoolType.ENEMY).GetObject(spawnPosition,true);
            Debug.Log("EnemySpawn GO retrieved from pool");
            enemyGOList.Add(enemyGO);
            InitializeEnemySpawned(enemyGO, enemy);
        }
    }

    private bool TrySpawnEnemy(EnemySO enemy)
    {
        int playerLevel = PlayerController.instance.GetPlayerLevel();

        float enemySpawnChance = 0;

        if(playerLevel <= enemy.maxSpawnRateLevel)
        {
            float t = ((float)playerLevel -  (float)enemy.spawnStartLevel)/((float)enemy.maxSpawnRateLevel - (float)enemy.spawnStartLevel);
            enemySpawnChance = Mathf.Lerp(enemy.initialSpawnChance, enemy.maxSpawnChance, t);
        }
        else if(playerLevel > enemy.maxSpawnRateLevel)
        {
            float t = ((float)playerLevel -  (float)enemy.maxSpawnRateLevel)/((float)enemy.spawnStopLevel - (float)enemy.maxSpawnRateLevel);
            enemySpawnChance = Mathf.Lerp(enemy.maxSpawnChance, 0f, t);
        }

        return UnityEngine.Random.Range(0, 100) < enemySpawnChance;
    }

    private Vector2 GenerateSpawnPosition()
    {
        bool spawnPositionInCamera = true;
        Vector2 spawnPosition = new Vector2(0,0);

        if (spawnAreas.Length == 0)
            return Vector2.zero;

        while (spawnPositionInCamera)
        {
            int spawnAreaselector = UnityEngine.Random.Range(0, spawnAreas.Length);
            
            Vector2 spawnZoneBounds = spawnAreas[spawnAreaselector].GetComponent<SpriteRenderer>().bounds.extents;
            Vector2 spawnZoneCenter = spawnAreas[spawnAreaselector].GetComponent<SpriteRenderer>().bounds.center;

            float enemyXPosition = UnityEngine.Random.Range(spawnZoneCenter.x - spawnZoneBounds.x, spawnZoneCenter.x + spawnZoneBounds.x);
            float enemyYPosition = UnityEngine.Random.Range(spawnZoneCenter.y - spawnZoneBounds.y, spawnZoneCenter.y + spawnZoneBounds.y);

            spawnPosition = new Vector2(enemyXPosition, enemyYPosition);
            
            Vector3 spawnPositionViewportCoor = Camera.main.WorldToViewportPoint(spawnPosition);

            spawnPositionInCamera = spawnPositionViewportCoor.x >= 0 && spawnPositionViewportCoor.x <= 1 &&
                                    spawnPositionViewportCoor.y >= 0 && spawnPositionViewportCoor.y <= 1;
        }

        return spawnPosition;
    }

    private void InitializeEnemySpawned(GameObject enemyInstantiated, EnemySO enemySelected)
    {
        enemyInstantiated.GetComponent<EnemySkills>().InitializeEnemySkills(enemySelected);
        enemyInstantiated.GetComponent<EnemyMovement>().InitializeEnemyMovement(enemySelected);
        enemyInstantiated.GetComponent<EnemyGraphics>().InitializeEnemyGraphics(enemySelected);
    }

    public List<GameObject> GetEnemiesGO() => enemyGOList;
}
