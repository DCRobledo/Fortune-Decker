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
        if(GetData().targetPlayer)
        {
            ModifyPlayerStat();
        }

        base.Execute();
    }

    private void ModifyPlayerStat()
    {
        switch(GetData().targetStat)
        {
            case TargetStat.SPEED:
                PlayerController.instance.IncreasePlayerSpeed(GetData().statModifier, GetData().duration);
            break;

            case TargetStat.DAMAGE:

            break;

            case TargetStat.HEALTH:
                PlayerController.instance.IncreasePlayerLifes((int) GetData().statModifier);
            break;

            default: break;
        }
    }


    public new EffectCardSO GetData()
    {
        return this.dataSO as EffectCardSO;
    }
}
