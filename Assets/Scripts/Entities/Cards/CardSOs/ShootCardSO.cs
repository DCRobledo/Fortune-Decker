using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Shoot Card", menuName = "ScritableObjects/Cards/Create New Shoot Card", order = 1)]
public class ShootCardSO : CardSO
{
    [Header("Shoot Data")]

    [Range(1, 8)]
    public int projectiles;

    [Range(0f, 360f)]
    public float angle;

    public ProjectileSpeed speed;
    
    public ProjectileRange range;

    [Range(0, 10)]
    public int pierceCharges;

    [Range(0f, 3f)]
    public float burstDuration;

    [Range(0f, 1f)]
    public float delayBetweenProjectiles;

    public Sprite projectileSprite;

    public GameObject projectilePrefab;
}