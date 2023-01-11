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
        Transform targetTransform = PlayerController.instance.GetPlayerTransform();

        if(!GetData().spawnOnPlayer)
        {
            targetTransform.position = PlayerController.instance.GetAimDirection();
        }

        GameObject AOE = GameObject.Instantiate(GetData().AOEPrefab, targetTransform.position, Quaternion.identity, targetTransform);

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
