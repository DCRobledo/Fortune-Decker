using System;
using UnityEngine;


[System.Serializable]
public class AOECard : Card
{
    [SerializeField]
    private AOECardParameters AOECardParameters;


    public AOECard(CardParameters cardParameters, AOECardParameters AOECardParameters) : base (cardParameters)
    {
        this.cardType = CardType.AOE;

        this.AOECardParameters = AOECardParameters;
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
