using System;
using UnityEngine;

[System.Serializable]
public class FinalCard : Card
{
    public FinalCard(CardParameters cardParameters) : base (cardParameters)
    {
        this.cardType = CardType.FINAL;
    }
}
