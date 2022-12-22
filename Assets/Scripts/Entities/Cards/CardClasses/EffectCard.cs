using System;
using UnityEngine;


[System.Serializable]
public class EffectCard : Card
{

    public override void Execute()
    {
        Debug.Log("EffectCard");

        base.Execute();
    }
}
