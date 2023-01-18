using System;
using UnityEngine;


[System.Serializable]
public class DashCard : Card
{
    public DashCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        Debug.Log("DashCard");

        base.Execute();
    }


    public new DashCardSO GetData()
    {
        return this.dataSO as DashCardSO;
    }
}