using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Effect Card", menuName = "ScritableObjects/Cards/Create New Effect Card", order = 1)]
public class EffectCardSO : CardSO
{
    [Header("Effect Data")]

    [Range(1, 8)]
    public int duration;

    public TargetStat targetStat;

    [Range(0.1f, 100f)]
    public float statModifier;

    public bool targetPlayer;
}