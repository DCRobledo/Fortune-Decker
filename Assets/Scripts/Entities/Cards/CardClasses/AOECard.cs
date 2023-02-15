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
        if(!GetData().spawnOnPlayer)
        {
            BulletTimeManager.instance.EnterBulletTime(true);

            BulletTimeManager.exitBulletTimeEvent += CreateAOE;
            BulletTimeManager.exitBulletTimeEvent += base.Execute;
        }

        else
        {
            CreateAOE();

            base.Execute();
        }
    }

    public void CreateAOE()
    {
        // Instantiate the AOE
        Vector2 targetPosition = GetData().spawnOnPlayer ? PlayerController.instance.GetPlayerPosition() : BulletTimeManager.instance.GetTooltipPosition();

        GameObject AOE = GameObject.Instantiate(GetData().AOEPrefab, targetPosition, Quaternion.identity);

        if(GetData().attachToPlayer)
        {
            AOE.transform.SetParent(PlayerController.instance.GetPlayerTransform());
        }

        // Rotate it accordingly
        if(GetData().rotateToTarget)
        {
            Vector2 targetDirection = PlayerController.instance.GetAimDirection();

            AOE.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan(targetDirection.y / targetDirection.x) * Mathf.Rad2Deg);

            if(targetDirection.x < 0) 
            {
                Quaternion localRotation = AOE.transform.localRotation;

                localRotation.eulerAngles += new Vector3(0, 0 , 180);

                AOE.transform.localRotation = localRotation;
            }
        }

        // Change its animator
        AOE.GetComponent<Animator>().runtimeAnimatorController = GetData().AOEAnimator;

        // Initialize its components
        AOE.GetComponent<EntityCollisions>().Init(GetData().isTrigger, delegate { AOE.GetComponent<Animator>().SetTrigger("activate"); });

        // Reset GameController events if needed
        if(!GetData().spawnOnPlayer)
        {
            BulletTimeManager.exitBulletTimeEvent -= CreateAOE;
            BulletTimeManager.exitBulletTimeEvent -= base.Execute;
        }
    }


    public new AOECardSO GetData()
    {
        return this.dataSO as AOECardSO;
    }
}
