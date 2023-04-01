using System;
using System.Collections.Generic;

using UnityEngine;

[DisallowMultipleComponent]
public class EntityStats : MonoBehaviour
{
    // This dictionary stores the duration of the effects to apply to the stats
    private Dictionary<Stat, float> statsDuration = new Dictionary<Stat, float>();

    // This dictionary stores the value the stat had before being modified
    private Dictionary<Stat, float> statsValues = new Dictionary<Stat, float>();

    // This dictionary stores the delegates which control when to reset an stat
    private Dictionary<Stat, Action<Card>> statsDelegate = new Dictionary<Stat, Action<Card>>();

    public delegate void SetStatDelegate(float value);
    public delegate float GetStatDelegate();


    public void ModifyStat(Stat stat, float modifier, int duration, SetStatDelegate setDelegate, GetStatDelegate getDelegate)
    {
        // Store original value
        float originalValue = getDelegate();
        statsValues[stat] = originalValue;

        // Modify the stat
        setDelegate(originalValue * modifier);

        // Record the duration
        statsDuration[stat] = duration + 1;

        // Create a delegate for reset
        statsDelegate[stat] = delegate { CheckStat(stat, setDelegate); };
        CardController.cardDiscartedEvent += statsDelegate[stat];
    }

    private void CheckStat(Stat stat, SetStatDelegate setDelegate)
    {
        statsDuration[stat]--;

        if(statsDuration[stat] <= 0)
        {
            setDelegate(statsValues[stat]);

            CardController.cardDiscartedEvent -= statsDelegate[stat];
        }
    }
}
