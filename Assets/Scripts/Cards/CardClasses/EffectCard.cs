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

            SpawnParticles(PlayerController.instance.GetPlayerTransform());
        }

        else
        {
            ModifyEnemiesStat();
        }

        base.Execute();
    }

    private void ModifyPlayerStat()
    {
        switch(GetData().stat)
        {
            case Stat.SPEED:
                PlayerController.instance.ModifySpeed(GetData().statModifier, GetData().duration);
            break;

            case Stat.DAMAGE:
                PlayerController.instance.ModifyExtraDamage(GetData().statModifier, GetData().duration);
            break;

            case Stat.COOLDOWN:
                PlayerController.instance.ModifyCoolDownReduction(GetData().statModifier, GetData().duration);
            break;

            case Stat.HEALTH:
                PlayerController.instance.ModifyLifes((int) GetData().statModifier);
            break;

            default: break;
        }
    }

    // TODO
    private void ModifyEnemiesStat()
    {
        switch(GetData().stat)
        {
            case Stat.SPEED:
                // EnemyController.instance.ModifySpeed(GetData().statModifier, GetData().duration);
            break;

            case Stat.DAMAGE:
                // EnemyController.instance.ModifyExtraDamage(GetData().statModifier, GetData().duration);
            break;

            case Stat.COOLDOWN:
                // EnemyController.instance.ModifyCoolDownReduction(GetData().statModifier, GetData().duration);
            break;

            case Stat.HEALTH:
                // EnemyController.instance.ModifyLifes((int) GetData().statModifier);
            break;

            default: break;
        }
    }

    private void SpawnParticles(Transform parent)
    {
        ServiceLocator.instance.GetService<IInstantiationService>().InstantiateObject(GetData().particles, parent);
    }

    public new EffectCardSO GetData()
    {
        return this.dataSO as EffectCardSO;
    }
}
