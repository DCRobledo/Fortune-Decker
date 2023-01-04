using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGO : MonoBehaviour
{
    private string description;
    public EnemyType enemyType
    { 
        get => enemyType; 
        private set => enemyType = value;
    }

    public void ImportProperties(EnemySO enemySO) 
    {
        this.description = enemySO.description;
        this.enemyType = enemySO.enemyType;
        InitilizeEnemyGO();
    }

    private void InitilizeEnemyGO()
    {
        this.GetComponent<EnemyGraphics>().InitializeEnemyGraphics(enemyType);
        this.GetComponent<EnemyMovement>().InitializeEnemyMovement(enemyType);
        this.GetComponent<EnemyActions>().InitializeEnemyActions(enemyType);
    }
}
