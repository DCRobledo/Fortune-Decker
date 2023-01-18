using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Dash Card", menuName = "ScritableObjects/Cards/Create New Dash Card", order = 1)]
public class DashCardSO : CardSO
{
    [Space(15)]

    [Header("Dash Settings")]

    [Space(5)]

    public bool resetDashOnKill;

    [Range(0, 8)]
    public int duration;

    [Space(10)]

    public TargetStat targetStat;

    [Space(10)]

    public RuntimeAnimatorController dashAnimator;
}
