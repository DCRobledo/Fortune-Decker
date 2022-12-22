using System;
using UnityEngine;

[System.Serializable]
public class FinalCard : Card
{
    public override void Execute()
    {
        Debug.Log("FinalCard");

        base.Execute();
    }
}
