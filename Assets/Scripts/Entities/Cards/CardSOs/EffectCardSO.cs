using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Effect Card", menuName = "ScritableObjects/Cards/Create New Effect Card", order = 1)]
public class EffectCardSO : CardSO
{
    [Space(15)]

    [Header("Effect Settings")]

    [Space(5)]

    [Range(0, 8)]
    public int duration;

    [Space(10)]

    public TargetStat targetStat;

    [Range(0f, 100f)]
    public float statModifier;

    [Space(10)]

    public bool targetPlayer;
}