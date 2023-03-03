using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyMovement : EntityMovement
{
    private GameObject player;

    [Header("Pathfinding")]
    [SerializeField]
    private AIPath aiPath;

    [SerializeField] [Range (0,10)]
    private float demonShootDistance;

    private bool isRooted;

    private void Start() {
        player = GameObject.Find("player");
        UpdateSpeed();
    }

    private void OnEnable() {
        //EnemyController.enemySpeedModifiedEvent += UpdateSpeed;
    }

    private void OnDisable() {
        //EnemyController.enemySpeedModifiedEvent -= UpdateSpeed;
    }

    private void UpdateSpeed() {
        aiPath.maxSpeed = speed + Random.Range(speed - speed*speedRandomRange, speed + speed*speedRandomRange);
    }

    public void InitializeEnemyMovement(EnemySO enemy)
    {
        this.speed = enemy.speed;
        this.speedRandomRange = enemy.speedRandomRange;
        if(enemy.enemyType == EnemyType.Demon) aiPath.endReachedDistance = demonShootDistance;
    }
}
