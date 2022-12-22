using System;
using UnityEngine;


[System.Serializable]
public class AOECard : Card
{
    public override void Execute()
    {
        Debug.Log("AOECard");

        base.Execute();
    }
}
