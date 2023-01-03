using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemyFactory : IEnemyFactory
{
    public IEnemy CreateEnemy()
    {
        Debug.Log("BasicEnemyFactory: CreateEnemy");
        return new BasicEnemy();
    }
}
