public interface IStatsService
{
    public void ModifyStat(TargetStat stat, float originalValue, float modifier, int duration);

    public void ResetStat(TargetStat stat);
}