using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Dash Card", menuName = "ScritableObjects/Cards/Create New Dash Card", order = 1)]
public class DashCardSO : CardSO
{
    [Header("Dash Data")]

    public bool resetDashOnKill;

    [Range(0, 8)]
    public int duration;

    public TargetStat targetStat;

    public RuntimeAnimatorController dashAnimator;
}
