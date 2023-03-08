using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[System.Serializable]
public class EnemyRepository : MonoBehaviour
{
    public static EnemyRepository instance;

    [SerializeField]
    private List<EnemySO> availableEnemies;

    private void Awake()
    {
        instance = this;
    }

    public EnemySO GetEnemySO(EnemyType enemyType) => GetEnemySO(enemyType, EnemyLevel.Common);
    public EnemySO GetEnemySO(EnemyType enemyType, EnemyLevel enemyLevel)
    {
        return availableEnemies.Find(x => x.enemyType == enemyType && x.enemyLevel == enemyLevel);
    }
    public List<EnemySO> GetEnemiesAvailableAtLevel(int level)
    {
        return availableEnemies.FindAll(x => x.spawnStartLevel <= level && x.spawnStopLevel > level);
    }
}
