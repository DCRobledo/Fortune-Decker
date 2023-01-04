using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkullEnemyFactory : IEnemyFactory
{
    //CODE TO GENERATE ENEMIES BASED ON RANDOM AND LEVEL. ALSO POSITION
    public EnemySO CreateEnemy()
    {
        Debug.Log("BasicEnemyFactory: CreateEnemy SKULL");
        return EnemiesRepository.instance.GetEnemySO(EnemyType.SKULL);
    }
}
