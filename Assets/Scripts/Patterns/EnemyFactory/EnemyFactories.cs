using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkullEnemyFactory : IEnemyFactory
{
    public EnemySO CreateEnemy()
    {
        Debug.Log("BasicEnemyFactory: CreateEnemy SKULL");
        return EnemiesRepository.instance.GetEnemySO(EnemyType.SKULL);
    }
}
