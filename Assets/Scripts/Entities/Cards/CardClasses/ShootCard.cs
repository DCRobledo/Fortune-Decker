using System;
using UnityEngine;


[System.Serializable]
public class ShootCard : Card
{
    [SerializeField]
    private ShootCardParameters shootCardParameters;


    public ShootCard(CardParameters cardParameters, ShootCardParameters shootCardParameters) : base (cardParameters)
    {
        this.shootCardParameters = shootCardParameters;

        Init();
    }


    public override void Execute()
    {
        Debug.Log("ShootCard");

        base.Execute();
    }

    public override void Init()
    {
        this.cardType = CardType.SHOOT;

        base.Init();
    }


    public int GetProjectiles()
    {
        return this.shootCardParameters.projectiles;
    }

    public float GetAngle()
    {
        return this.shootCardParameters.angle;
    }

    public ProjectileSpeed GetSpeed()
    {
        return this.shootCardParameters.speed;
    }

    public ProjectileRange GetRange()
    {
        return this.shootCardParameters.range;
    }

    public Sprite GetProjectileSprite()
    {
        return this.shootCardParameters.projectileSprite;
    }

    public GameObject GetProjectilePrefab()
    {
        return this.shootCardParameters.projectilePrefab;
    }
}
