using System;
using UnityEngine;


[System.Serializable]
public class ShootCard : Card
{
    [SerializeField]
    private ShootCardParameters shootCardParameters;


    public ShootCard(CardParameters cardParameters, ShootCardParameters shootCardParameters) : base (cardParameters)
    {
        this.cardType = CardType.SHOOT;

        this.shootCardParameters = shootCardParameters;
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
