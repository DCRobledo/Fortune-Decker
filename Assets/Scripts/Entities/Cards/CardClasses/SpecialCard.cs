using System;
using UnityEngine;


[System.Serializable]
public class SpecialCard : Card
{
    public SpecialCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        Debug.Log("SpecialCard");

        base.Execute();
    }


    public new SpecialCardSO GetData()
    {
        return this.dataSO as SpecialCardSO;
    }
}
