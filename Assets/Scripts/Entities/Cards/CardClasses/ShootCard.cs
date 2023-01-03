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
        // Instantiate the projectile
        GameObject projectile = GameObject.Instantiate(GetData().projectilePrefab, PlayerController.instance.GetPlayerTransform());

        // Change its sprite
        projectile.GetComponent<SpriteRenderer>().sprite = GetData().projectileSprite;

        // Initialize its components
        projectile.GetComponent<ProjectileMovement>().Init(PlayerController.instance.GetAimDirection());
        projectile.GetComponent<ProjectileCollisions>().Init(true, GetData().pierceCharges);

        base.Execute();
    }


    public new ShootCardSO GetData()
    {
        return this.dataSO as ShootCardSO;
    }
}
