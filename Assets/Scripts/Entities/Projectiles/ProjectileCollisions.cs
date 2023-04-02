using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileCollisions : EntityCollisions
{
    private int pierceCharges;
    private int damage;

    private bool isPlayerProjectile;

    public void Init(bool isTrigger, bool isPlayerProjectile, int pierceCharges, int damage)
    {
        this.pierceCharges = pierceCharges;
        this.damage = damage;
        this.isPlayerProjectile = isPlayerProjectile;

        canCollideWith.Clear();

        canCollideWith.Add(isPlayerProjectile ? "Enemy" : "Player");

        base.Init(isTrigger, CheckCollision);
    }

    private void CheckCollision()
    {
        if(pierceCharges <= 0)
        {
            ObjectPoolController.instance.GetPool(ObjectPoolType.PROJECTILES).EnqueueObject(this.gameObject);
        }
        
        pierceCharges--; 
    }

    public override int GetDamage()
    {
        return this.damage;
    }

    public bool IsPlayerProjectile()
    {
        return this.isPlayerProjectile;
    }
}
