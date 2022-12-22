using System;
using UnityEngine;


[System.Serializable]
public class AOECard : Card
{
    public AOECard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        Debug.Log("AOECard");

        base.Execute();
    }


    public new AOECardSO GetData()
    {
        return this.dataSO as AOECardSO;
    }
}
