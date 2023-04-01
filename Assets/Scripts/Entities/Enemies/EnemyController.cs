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

    private List<EnemySO> availableEnemies = new List<EnemySO>();

    private ObjectPool enemyPool;

    private float secondsSinceLastSpawnCall = 0;

    private IGameFlowService gameFlowService;
    private IPauseService pauseService;

    [SerializeField] [Range(0, 20)]
    private int spawnCallsPerSecond;


    private void Awake() 
    {
        instance = this;
    }

    private void Start()
    {
        this.enemiesContainer = GameObject.Find("enemies");

        this.spawnAreas = GameObject.FindGameObjectsWithTag("SpawnArea");

        this.gameFlowService = ServiceLocator.instance.GetService<IGameFlowService>();
        this.pauseService = ServiceLocator.instance.GetService<IPauseService>();

        this.enemyPool = ObjectPoolController.instance.GetPool(ObjectPoolType.ENEMY);

        UpdateAvailableEnemies();
    }

    private void FixedUpdate()
    {
        secondsSinceLastSpawnCall += Time.fixedDeltaTime;

        // [drobledo]: Check if game is started and not paused
        if (gameFlowService.IsGameStarted() && !pauseService.IsGamePaused() && secondsSinceLastSpawnCall > 1f / spawnCallsPerSecond)
        {
            SpawnEnemies();

            secondsSinceLastSpawnCall = 0f;
        }

        // [drobledo]: PLACEHOLDER - Spawn enemy with input
        if(Input.GetKeyDown(KeyCode.P))
        {
            SpawnEnemies(true);
        }
        
    }

    private void OnEnable() 
    {
        // [drobledo]: Only update available enemies when they change
        PlayerController.levelUpEvent += UpdateAvailableEnemies;
    }

    private void OnDisable() 
    {
        PlayerController.levelUpEvent -= UpdateAvailableEnemies;
    }


    private void SpawnEnemies(bool forceSpawn = false)
    {
        foreach (EnemySO enemy in availableEnemies)
        {
            if(TrySpawnEnemy(enemy) || forceSpawn)
            {
                Vector2 spawnPosition = Vector2.zero;

                spawnPosition = GenerateSpawnPosition();

                if (spawnPosition != Vector2.zero)
                {
                    GameObject enemyGO = enemyPool.GetObject(spawnPosition);

                    enemyGOList.Add(enemyGO);

                    InitializeEnemySpawned(enemyGO, enemy);
                }
            }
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

    private void InitializeEnemySpawned(GameObject enemyInstantiated, EnemySO enemySelected)
    {
        enemyInstantiated.GetComponent<EnemySkills>().InitializeEnemySkills(enemySelected);

        enemyInstantiated.GetComponent<EnemyMovement>().InitializeEnemyMovement(enemySelected);
        
        enemyInstantiated.GetComponent<EnemyGraphics>().InitializeEnemyGraphics(enemySelected);

        enemyInstantiated.GetComponent<EnemyCollisions>().InitializeEnemyCollisions(enemySelected);
    }


    private Vector2 GenerateSpawnPosition()
    {
        bool spawnPositionInCamera = true;

        Vector2 spawnPosition = Vector2.zero;

        if (spawnAreas.Length == 0)
        {
            return Vector2.zero;
        }

        // [drobledo]: Prevent game from freezing
        int loopGuard = 0;
            
        while (loopGuard <= 1000 && spawnPositionInCamera)
        {
            int spawnAreaselector = UnityEngine.Random.Range(0, spawnAreas.Length);
            
            Vector2 spawnZoneBounds = spawnAreas[spawnAreaselector].GetComponent<SpriteRenderer>().bounds.extents;
            Vector2 spawnZoneCenter = spawnAreas[spawnAreaselector].GetComponent<SpriteRenderer>().bounds.center;

            float enemyXPosition = UnityEngine.Random.Range(spawnZoneCenter.x - spawnZoneBounds.x, spawnZoneCenter.x + spawnZoneBounds.x);
            float enemyYPosition = UnityEngine.Random.Range(spawnZoneCenter.y - spawnZoneBounds.y, spawnZoneCenter.y + spawnZoneBounds.y);

            spawnPosition = new Vector2(enemyXPosition, enemyYPosition);
            
            Vector3 spawnPositionViewportCoor = Camera.main.WorldToViewportPoint(spawnPosition);

            spawnPositionInCamera = IsSpawnPositionInCamera(spawnPositionViewportCoor);

            loopGuard++;
        }

        return spawnPosition;
    }

    public void ModifySpeed(float modifier, int duration)
    {
        foreach(GameObject enemyGO in enemyGOList)
        {
            EntityStats enemyStats = enemyGO.GetComponent<EntityStats>();
            EnemyMovement enemyMovement = enemyGO.GetComponent<EnemyMovement>();

            enemyStats.ModifyStat(
                Stat.SPEED,
                modifier,
                duration,
                new EntityStats.SetStatDelegate(enemyMovement.SetSpeed),
                new EntityStats.GetStatDelegate(enemyMovement.GetSpeed)
            );
        }
    }

    private bool IsSpawnPositionInCamera(Vector2 spawnPosition)
    {
        return spawnPosition.x >= 0 && spawnPosition.x <= 1 &&
               spawnPosition.y >= 0 && spawnPosition.y <= 1;
    }


    private void UpdateAvailableEnemies()
    {
        availableEnemies = EnemyRepository.instance.GetEnemiesAvailableAtLevel(PlayerController.instance.GetPlayerLevel());
    }

    public List<GameObject> GetEnemiesGO()
    {
        return this.enemyGOList;
    }

    public void StopAllEnemies()
    {
        foreach(GameObject enemy in enemyGOList)
        {
            enemy.GetComponent<EnemyMovement>().SetSpeed(0);
        }
    }

    public void DestroyEnemy(GameObject enemy)
    {
        Destroy(enemy);
    }

    public void DestroyAllEnemies()
    {
        foreach(GameObject enemy in enemyGOList)
        {
            Destroy(enemy);
        }
    }
}
