using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New AOE Card", menuName = "ScritableObjects/Cards/Create New AOE Card", order = 1)]
public class AOECardSO : CardSO
{
    [Header("AOE Data")]

    public bool spawnOnPlayer;

    public bool attachToPlayer;

    public bool shouldCollide;

    public bool activateOnCollision;

    public RuntimeAnimatorController AOEAnimator;

    public GameObject AOEPrefab;
}