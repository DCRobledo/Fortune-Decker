using System;
using UnityEngine;

public enum CardType
{
    SHOOT,
    AOE,
    EFFECT,
    SPECIAL,
    FINAL
}

[System.Serializable]
public class Card
{
    [SerializeField]
    private String name;

    [SerializeField]
    private String description;

    [SerializeField]
    private CardType cardType;


    public CardType GetCardType()
    {
        return this.cardType;
    }
}
