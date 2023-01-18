using System;
using UnityEngine;

public abstract class CardSO : ScriptableObject
{
    [Header("General Data")]

    public String description;

    public CardType cardType;

    public CardRarity rarity;

    [Range(1, 4)]
    public int level;

    [Range(0, 100)]
    public int damage;

    [Range(1, 10)]
    public int maxUsages;

    [Range(0.1f, 5f)]
    public float cooldown;

    public bool destroyOnDiscard;

    public Sprite cardSprite;
}