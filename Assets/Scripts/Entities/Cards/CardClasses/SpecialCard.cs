using System;
using UnityEngine;

[System.Serializable]
public class SpecialCard : Card
{
    public override void Execute()
    {
        Debug.Log("SpecialCard");

        base.Execute();
    }
}
