using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemiesRepository : MonoBehaviour
{
    public static EnemiesRepository instance;

    [SerializeField]
    private List<EnemySO> availableEnemies;

    private void Awake()
    {
        instance = this;
    }

    public EnemySO GetEnemySO(EnemyType enemyType)
    {
        return availableEnemies.Find(x => x.enemyType == enemyType);
    }
}
