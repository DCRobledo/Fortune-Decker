using System;
using UnityEngine;


// Card enums
public enum CardType
{
    SHOOT,
    AOE,
    EFFECT,
    SPECIAL,
    FINAL
}

public enum CardRarity 
{
    COMMON,
    INFREQUENT,
    RARE,
    SPECIAL,
    WIN
}


[System.Serializable]
public class Card
{
    [Header("Card")]

    public String name;

    public String description;

    public CardType cardType;

    public CardRarity rarity;

    [Range(1, 4)]
    public int level = 1;

    [Range(0, 100)]
    public int damage = 10;

    [Range(1, 10)]
    public int maxUsages = 1;

    protected int usages;

    [Range(0.1f, 1f)]
    public float cooldown = 0.5f;

    public Color color;

    public Sprite cardSprite;

    public Action cardDiscartedEvent;
}
