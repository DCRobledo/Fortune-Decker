using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

[DisallowMultipleComponent]
[RequireComponent(typeof(AIPath))]
public class EnemyMovement : EntityMovement
{
    [Header("Pathfinding")]

    [SerializeField]
    private AIPath aiPath;

    [SerializeField] [Range (0,10)]
    private float demonShootDistance;

    private bool isRooted;


    private void Start() 
    {
        UpdateSpeed();
    }

    private void OnEnable() 
    {
        // EnemyController.enemySpeedModifiedEvent += UpdateSpeed;
    }

    private void OnDisable() 
    {
        // EnemyController.enemySpeedModifiedEvent -= UpdateSpeed;
    }


    private void UpdateSpeed() 
    {
        aiPath.maxSpeed = speed + Random.Range(speed - speed*speedRandomRange, speed + speed*speedRandomRange);
    }

    public void InitializeEnemyMovement(EnemySO enemy)
    {
        this.speed = enemy.speed;

        this.speedRandomRange = enemy.speedRandomRange;

        if(enemy.enemyType == EnemyType.DEMON)
        {
            aiPath.endReachedDistance = demonShootDistance;
        } 
    }

    public override void SetSpeed(float speed)
    {
        aiPath.maxSpeed = speed;

        base.SetSpeed(speed);
    }

    public override float GetSpeed()
    {
        return aiPath.maxSpeed;
    }
}
