using System;
using UnityEngine;


[System.Serializable]
public class ShootCard : Card
{
    public ShootCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }

    public override void Execute()
    {
        Debug.Log("ShootCard");

        base.Execute();
    }
}
