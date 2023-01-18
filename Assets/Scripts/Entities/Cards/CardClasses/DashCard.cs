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
        PlayerController.instance.ModifyDash(GetData().dashAnimator, GetData().duration);

        base.Execute();
    }


    public new DashCardSO GetData()
    {
        return this.dataSO as DashCardSO;
    }
}