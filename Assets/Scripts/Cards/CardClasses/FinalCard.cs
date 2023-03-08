using UnityEngine;

[System.Serializable]
public class FinalCard : Card
{
    public FinalCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        ServiceLocator.instance.GetService<IGameFlowService>().OnEndSequence(true, CardController.instance.GetNumOfCards());

        base.Execute();
    }


    public new FinalCardSO GetData()
    {
        return this.dataSO as FinalCardSO;
    }
}