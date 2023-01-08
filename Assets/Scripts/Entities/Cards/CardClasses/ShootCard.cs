using System;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class ShootCard : Card
{
    public ShootCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        // Check if we need a handler
        if(GetData().burstDuration > 0)
        {
            if(BurstHandler.instance.IsActive())
            {
                return;
            }

            BurstHandler.instance.HandleBurst(GetData());
        }

        else
        {
            for(int i = 0; i < GetData().projectiles; i++)
            {
                // Instantiate the projectile
                GameObject projectile = GameObject.Instantiate(GetData().projectilePrefab, PlayerController.instance.GetPlayerTransform());

                // Change its sprite
                projectile.GetComponent<SpriteRenderer>().sprite = GetData().projectileSprite;

                // Initialize its components
                projectile.GetComponent<ProjectileCollisions>().Init(true, GetData().pierceCharges);

                Vector3 targetDirection = Quaternion.Euler(0, 0, GetData().angle * (i - 1)) * PlayerController.instance.GetAimDirection();
                projectile.GetComponent<ProjectileMovement>().Init(targetDirection, (int) GetData().speed, (int) GetData().range);
            }
        }

        base.Execute();
    }


    public new ShootCardSO GetData()
    {
        return this.dataSO as ShootCardSO;
    }
}
