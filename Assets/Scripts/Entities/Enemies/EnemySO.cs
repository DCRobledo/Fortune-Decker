using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "ScritableObjects/Enemies/Create New Enemy", order = 1)]
public class EnemySO : ScriptableObject
{
    [Header("General Data")]

    public String description;

    public EnemyType enemyType;

    public EnemySpecialAbilities enemySpecialAbilities;

    public EnemySpeed speed;

    [Range(1, 4)]
    public int level;

    [Range(0, 10)]
    public int health;

    [Range(0, 100)]
    public int damage;

    public Sprite enemySprite;
}
