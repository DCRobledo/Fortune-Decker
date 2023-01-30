using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsLocator
{
    private static IStatsService statsService;

    public static IStatsService GetStatsService()
    {
        return statsService;
    }

    public static void SetStatsService(IStatsService _statsService)
    {
        statsService = _statsService;
    }
}
