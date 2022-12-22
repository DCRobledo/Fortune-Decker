using System;
using UnityEngine;


[System.Serializable]
public class EffectCard : Card
{
    public EffectCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        Debug.Log("EffectCard");

        base.Execute();
    }


    public new EffectCardSO GetData()
    {
        return this.dataSO as EffectCardSO;
    }
}
