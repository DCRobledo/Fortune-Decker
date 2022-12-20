using System;
using UnityEngine;


[System.Serializable]
public class EffectCard : Card
{
    [SerializeField]
    private EffectCardParameters effectCardParameters;


    public EffectCard(CardParameters cardParameters, EffectCardParameters effectCardParameters) : base (cardParameters)
    {
        Init();

        this.effectCardParameters = effectCardParameters;
    }


    public override void Execute()
    {
        Debug.Log("EffectCard");

        base.Execute();
    }

    public override void Init()
    {
        this.cardType = CardType.EFFECT;

        base.Init();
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
