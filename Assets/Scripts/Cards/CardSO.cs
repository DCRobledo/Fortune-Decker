using System;

using UnityEngine;

public abstract class CardSO : ScriptableObject
{
    [Header("General Settings")]

    [Space(5)]

    public String description;

    public CardType cardType;

    [Space(10)]

    public CardRarity rarity;

    [Range(1, 4)]
    public int level;

    [Space(10)]

    [Range(0, 100)]
    public int damage;

    [Range(1, 10)]
    public int maxUsages;

    [Range(0.1f, 5f)]
    public float cooldown;

    public bool destroyOnDiscard;

    [Space(10)]

    public Sprite cardSprite;

    [Space(10)]

    public String soundName;

    [Space(10)]

    public GameObject cardParticles;
}