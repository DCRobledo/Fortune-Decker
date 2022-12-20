using System;
using UnityEngine;


[System.Serializable]
public class AOECard : Card
{
    [SerializeField]
    private AOECardParameters AOECardParameters;


    public AOECard(CardParameters cardParameters, AOECardParameters AOECardParameters) : base (cardParameters)
    {
        Init();

        this.AOECardParameters = AOECardParameters;
    }


    public override void Execute()
    {
        Debug.Log("AOECard");

        base.Execute();
    }

    public override void Init()
    {
        this.cardType = CardType.AOE;

        base.Init();
    }



    public bool GetExpand()
    {
        return this.AOECardParameters.expand;
    }

    public bool GetAOESprite()
    {
        return this.AOECardParameters.AOESprite;
    }
}
