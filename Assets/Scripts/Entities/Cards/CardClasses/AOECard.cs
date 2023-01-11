using System;
using UnityEngine;


[System.Serializable]
public class AOECard : Card
{
    public AOECard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        CreateAOE();

        base.Execute();
    }

    public void CreateAOE()
    {
        // Instantiate the AOE
        Vector2 targetPosition = GetData().spawnOnPlayer ? PlayerController.instance.GetPlayerPosition() : PlayerController.instance.GetMousePosition();

        GameObject AOE = GameObject.Instantiate(GetData().AOEPrefab, targetPosition, Quaternion.identity);

        // Change its animator
        AOE.GetComponent<Animator>().runtimeAnimatorController = GetData().AOEAnimator;

        // Initialize its components
        AOE.GetComponent<AOECollisions>().Init(GetData().shouldCollide);
    }


    public new AOECardSO GetData()
    {
        return this.dataSO as AOECardSO;
    }
}
