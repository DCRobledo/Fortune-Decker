using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New AOE Card", menuName = "ScritableObjects/Cards/Create New AOE Card", order = 1)]
public class AOECardSO : CardSO
{
    [Header("AOE Data")]

    public bool expand;

    public Sprite AOESprite;
}