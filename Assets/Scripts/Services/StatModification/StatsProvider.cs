using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsProvider : IStatsService
{
    private Dictionary<TargetStat, float> statsEffects = new Dictionary<TargetStat, float>();

    private Dictionary<TargetStat, float> statsValues = new Dictionary<TargetStat, float>();


    public void ModifyStat(TargetStat stat, float originalValue, float modifier, int duration)
    {
        if(!statsEffects.ContainsKey(stat) || statsEffects[stat] <= 0)
        {
            // Store original value
            statsValues[stat] = originalValue;

            // Modify the stat
            PlayerController.instance.SetPlayerSpeed((int) (originalValue * modifier));

            // Record the effect in the dictionary
            statsEffects[stat] = duration + 1;

            // Create delegate for reset
            if(duration > 0)
            {
                CardController.cardDiscartedEvent += (context) => { CheckStat(stat); };
            }
        }
    }

    public void ResetStat(TargetStat stat)
    {
        PlayerController.instance.SetPlayerSpeed((int) statsValues[stat]);

        statsEffects[stat] = 0;

        CardController.cardDiscartedEvent -= (context) => { CheckStat(stat); };
    }

    private void CheckStat(TargetStat stat)
    {
        Debug.Log("Hello");

        statsEffects[stat]--;

        if(statsEffects[stat] <= 0)
        {
            ResetStat(stat);
        }
    }
}
