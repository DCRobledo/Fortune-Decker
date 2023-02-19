using System;

using UnityEngine;

[CreateAssetMenu(fileName = "New Shoot Card", menuName = "ScritableObjects/Cards/Create New Shoot Card", order = 1)]
public class ShootCardSO : CardSO
{
    [Space(15)]

    [Header("Shoot Settings", order = 0)]

    [Space(5)]

    [Range(1, 8)]
    public int projectiles;

    [Range(0f, 360f)]
    public float angle;

    [Space(10)]

    public ProjectileSpeed speed;
    
    public ProjectileRange range;

    [Space(10)]

    [Range(0, 10)]
    public int pierceCharges;

    [Space(10)]

    [Range(0f, 3f)]
    public float burstDuration;

    [Range(0f, 1f)]
    public float delayBetweenProjectiles;

    [Space(10)]

    public Sprite projectileSprite;

    public GameObject projectilePrefab;
}