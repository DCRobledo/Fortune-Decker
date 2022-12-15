using System;
using UnityEngine;


// Effect Card enums
public enum TargetStat 
{
    SPEED,
    DAMAGE,
    HEALTH,
    COOLDOWN
}


[System.Serializable]
public class EffectCard : Card
{
    [Header("Effect Card")]

    [Range(1, 8)]
    public int duration = 4;

    [Range(0.1f, 4f)]
    public float statModifier = 1.5f;

    public bool targetPlayer;

    public TargetStat targetStat;
}
