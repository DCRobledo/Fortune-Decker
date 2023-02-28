using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "ScritableObjects/Enemies/Create New Enemy", order = 1)]
public class EnemySO : ScriptableObject
{
    

    [Header ("Gameplay Parameters")]
    public float speed = 10f;

    [SerializeField] [Range(0, 1f)]
    public float speedRandomRange = .2f;

    public EnemyType enemyType;
    public EnemyLevel enemyLevel;
    public int health = 20;
    public int experiencePoints;

    [SerializeField][Range(0.1f, 10)]
    private float shootFrequency;
    private float shootDistance;
    private float demonShootSpeed;

    [Header("Spawn Parameters")]
    [SerializeField]
    public int spawnStartLevel = 1;
    [SerializeField]
    public int spawnStopLevel = 10;
    [SerializeField]
    public int maxSpawnRateLevel = 5;
    [SerializeField][Range(0,100)]
    public float maxSpawnChance = 1f;
    [SerializeField][Range(0,100)]
    public float initialSpawnChance = 0.5f;
}
