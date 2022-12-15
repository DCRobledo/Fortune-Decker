using System;
using UnityEngine;

[System.Serializable]
public struct CardParameters
{
    public String description;

    public CardRarity rarity;

    [Range(1, 4)]
    public int level;

    [Range(0, 100)]
    public int damage;

    [Range(1, 10)]
    public int maxUsages;

    [Range(0.1f, 1f)]
    public float cooldown;

    public Sprite cardSprite;


    public CardParameters
    (
        String description,
        CardRarity rarity,
        int level,
        int damage,
        int maxUsages,
        float cooldown,
        Sprite cardSprite
    )
    {
        this.description = description;
        this.rarity = rarity;
        this.level = level;
        this.damage = damage;
        this.maxUsages = maxUsages;
        this.cooldown = cooldown;
        this.cardSprite = cardSprite;
    }
}

[System.Serializable]
public struct ShootCardParameters
{
    [Range(1, 8)]
    public int projectiles;

    [Range(0f, 360f)]
    public float angle;

    public ProjectileSpeed speed;
    
    public ProjectileRange range;

    public bool isPiercing;

    public Sprite projectileSprite;

    public GameObject projectilePrefab;

    public ShootCardParameters
    (
        int projectiles,
        float angle,
        ProjectileSpeed speed,
        ProjectileRange range,
        bool isPiercing,
        Sprite projectileSprite,
        GameObject projectilePrefab
    ) 
    {   
        this.projectiles = projectiles;
        this.angle = angle;
        this.speed = speed;
        this.range = range;
        this.isPiercing = isPiercing;
        this.projectileSprite = projectileSprite;
        this.projectilePrefab = projectilePrefab;
    }
}

[System.Serializable]
public struct AOECardParameters
{
    public bool expand;

    public Sprite AOESprite;


    public AOECardParameters
    (
        bool expand,
        Sprite AOESprite
    )
    {
        this.expand = expand;
        this.AOESprite = AOESprite;
    }
}

[System.Serializable]
public struct EffectCardParameters
{
    [Range(1, 8)]
    public int duration;

    [Range(0.1f, 4f)]
    public float statModifier;

    public bool targetPlayer;

    public TargetStat targetStat;


    public EffectCardParameters
    (
        int duration,
        float statModifier,
        bool targetPlayer,
        TargetStat targetStat
    )
    {
        this.duration = duration;
        this.statModifier = statModifier;
        this.targetPlayer = targetPlayer;
        this.targetStat = targetStat;
    }
}