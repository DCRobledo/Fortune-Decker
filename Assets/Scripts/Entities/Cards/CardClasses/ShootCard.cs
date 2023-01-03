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
        GameObject projectile = GameObject.Instantiate(GetData().projectilePrefab, PlayerController.instance.GetPlayerTransform());

        projectile.GetComponent<ProjectileMovement>().SetTargetDirection(PlayerController.instance.GetAimDirection());

        base.Execute();
    }


    public new ShootCardSO GetData()
    {
        return this.dataSO as ShootCardSO;
    }
}
