using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCollisions : EntityCollisions
{
    private float health;
    private float speed;

    private bool isOnRoot;
    
    private int experiencePoints;

    private IAudioService audioService;

    public void InitializeEnemyCollisions(EnemySO enemyData)
    {
        this.health = enemyData.health;
        this.experiencePoints = enemyData.experiencePoints;

        audioService = ServiceLocator.instance.GetService<IAudioService>();
    }

    private void OnEnable() 
    {
        this.collisionEvent += OnEnemyHit;
    }

    private void OnDisable() 
    {
        this.collisionEvent -= OnEnemyHit;
    }

    private void OnEnemyHit(GameObject hitter)
    {
        EntityCollisions entityCollisions;

        if(hitter.TryGetComponent<EntityCollisions>(out entityCollisions))
        {
            if(hitter.tag.Equals("AOE") || (hitter.GetComponent<ProjectileCollisions>().IsPlayerProjectile()))
            {
                health -= entityCollisions.GetDamage();

                audioService.PlaySound("enemy_hit");

                if(health <= 0)
                {
                    PlayerController.instance.GainExperience(experiencePoints);

                    ObjectPoolController.instance.GetPool(ObjectPoolType.ENEMY).EnqueueObject(this.gameObject);

                    return;
                }

                if(entityCollisions.GetSpeedModifier() <= 0 && !isOnRoot)
                {
                    OnRootBeggin();
                }
            }
        }
    }

    private void OnRootBeggin()
    {
        this.speed = this.GetComponent<EnemyMovement>().GetSpeed();

        this.GetComponent<EnemyMovement>().SetSpeed(0f);

        this.GetComponent<EnemyGraphics>().SetAnimatorTrigger("root");

        isOnRoot = true;
    }

    public void OnRootEnd()
    {
        this.GetComponent<EnemyMovement>().SetSpeed(speed);

        isOnRoot = false;
    }
}
