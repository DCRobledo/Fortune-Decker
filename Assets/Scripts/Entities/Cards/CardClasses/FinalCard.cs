using System;
using UnityEngine;

[System.Serializable]
public class FinalCard : Card
{
    public FinalCard(CardParameters cardParameters) : base (cardParameters)
    {
        Init();
    }

    public override void Execute()
    {
        Debug.Log("FinalCard");

        base.Execute();
    }

    public override void Init()
    {
        this.cardType = CardType.FINAL;

        base.Init();
    }

}
