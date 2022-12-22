using System;
using UnityEngine;


[System.Serializable]
public class FinalCard : Card
{
    public FinalCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        Debug.Log("FinalCard");

        base.Execute();
    }


    public new FinalCardSO GetData()
    {
        return this.dataSO as FinalCardSO;
    }
}
