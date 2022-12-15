using System;
using UnityEngine;


[System.Serializable]
public class EffectCard : Card
{
    [SerializeField]
    private EffectCardParameters effectCardParameters;


    public EffectCard(CardParameters cardParameters, EffectCardParameters effectCardParameters) : base (cardParameters)
    {
        this.cardType = CardType.EFFECT;

        this.effectCardParameters = effectCardParameters;
    }


    public int GetDuration()
    {
        return this.effectCardParameters.duration;
    }

    public float GetStatModifier()
    {
        return this.effectCardParameters.statModifier;
    }

    public bool GetTargetPlayer()
    {
        return this.effectCardParameters.targetPlayer;
    }

    public TargetStat GetTargetStat()
    {
        return this.effectCardParameters.targetStat;
    }
}
