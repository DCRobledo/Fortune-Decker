using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New AOE Card", menuName = "ScritableObjects/Cards/Create New AOE Card", order = 1)]
public class AOECardSO : CardSO
{
    [Space(15)]

    [Header("AOE Settings")]

    [Space(5)]

    public bool spawnOnPlayer;

    public bool attachToPlayer;

    public bool rotateToTarget;

    [Space(10)]

    public bool shouldCollide;

    public bool activateOnCollision;

    [Space(10)]

    public RuntimeAnimatorController AOEAnimator;

    public GameObject AOEPrefab;
}