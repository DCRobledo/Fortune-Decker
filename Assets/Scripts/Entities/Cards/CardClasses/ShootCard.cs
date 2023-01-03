using System;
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
        for(int i = 0; i < GetData().projectiles; i++)
        {
            // Instantiate the projectile
            GameObject projectile = GameObject.Instantiate(GetData().projectilePrefab, PlayerController.instance.GetPlayerTransform());

            // Change its sprite
            projectile.GetComponent<SpriteRenderer>().sprite = GetData().projectileSprite;

            // Initialize its components
            projectile.GetComponent<ProjectileCollisions>().Init(true, GetData().pierceCharges);

            Vector3 targetDirection = Quaternion.Euler(0, 0, GetData().angle * (i - 1)) * PlayerController.instance.GetAimDirection();
            projectile.GetComponent<ProjectileMovement>().Init(targetDirection);

            base.Execute();
        }
    }


    public new ShootCardSO GetData()
    {
        return this.dataSO as ShootCardSO;
    }
}
