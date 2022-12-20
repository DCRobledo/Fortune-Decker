using System;
using UnityEngine;

[System.Serializable]
public class SpecialCard : Card
{
    public SpecialCard(CardParameters cardParameters) : base (cardParameters)
    {
        Init();
    }

    public override void Execute()
    {
        Debug.Log("SpecialCard");

        base.Execute();
    }

    public override void Init()
    {
        this.cardType = CardType.SPECIAL;

        base.Init();
    }

}
