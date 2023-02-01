using System;
using UnityEngine;


[System.Serializable]
public class EffectCard : Card
{
    private IStatsService statsService;


    public EffectCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        statsService = StatsLocator.GetStatsService();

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
                // PlayerController.instance.ModifySpeed(GetData().statModifier, GetData().duration);
                statsService.ModifyStat(TargetStat.SPEED, PlayerController.instance.GetPlayerSpeed(), GetData().statModifier, GetData().duration);
            break;

            case TargetStat.DAMAGE:
                PlayerController.instance.ModifyExtraDamage(GetData().statModifier, GetData().duration);
            break;

            case TargetStat.COOLDOWN:
                PlayerController.instance.ModifyCoolDownReduction(GetData().statModifier, GetData().duration);
            break;

            case TargetStat.HEALTH:
                PlayerController.instance.ModifyLifes((int) GetData().statModifier);
            break;

            default: break;
        }
    }


    public new EffectCardSO GetData()
    {
        return this.dataSO as EffectCardSO;
    }
}
