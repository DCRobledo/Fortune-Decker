using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "ScritableObjects/Create New Card", order = 1)]
public class CardSO : ScriptableObject
{
    public String description;

    public CardType cardType;

    public CardRarity rarity;

    [Range(1, 4)]
    public int level;

    [Range(0, 100)]
    public int damage;

    [Range(1, 10)]
    public int maxUsages;

    [Range(0.1f, 1f)]
    public float cooldown;

    public Sprite cardSprite;
}
