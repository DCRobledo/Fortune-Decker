using System;
using UnityEngine;

// Shoot Card enums
public enum ProjectileSpeed 
{
    SLOW,
    MEDIUM,
    FAST
}

public enum ProjectileRange 
{
    MEELE,
    SHORT,
    MEDIUM,
    LONG,
    INFINITE
}

[System.Serializable]
public class ShootCard : Card
{
    [Header("Shoot Card")]

    [Range(1, 8)]
    public int projectiles = 1;

    [Range(0f, 360f)]
    public float angle = 0f;

    public ProjectileSpeed speed;
    
    public ProjectileRange range;

    public bool isPiercing;

    public Sprite projectileSprite;

    public GameObject projectile;
}
