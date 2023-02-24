using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileCollisions : EntityCollisions
{
    private int pierceCharges;

    public void Init(bool isTrigger, bool isPlayerProjectile, int pierceCharges)
    {
        this.pierceCharges = pierceCharges;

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
}
