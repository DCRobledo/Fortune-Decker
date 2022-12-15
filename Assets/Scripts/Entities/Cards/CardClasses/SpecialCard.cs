using System;
using UnityEngine;

[System.Serializable]
public class SpecialCard : Card
{
    public SpecialCard(CardParameters cardParameters) : base (cardParameters)
    {
        this.cardType = CardType.SPECIAL;
    }
}
