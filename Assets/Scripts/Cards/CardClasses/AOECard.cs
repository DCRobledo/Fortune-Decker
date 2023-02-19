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
        if(!GetData().spawnOnPlayer && DeviceHandler.instance.IsGamePad())
        {
            BulletTimeSwitcher.instance.EnterBulletTime(true);

            BulletTimeSwitcher.exitBulletTimeEvent += CreateAOE;
            BulletTimeSwitcher.exitBulletTimeEvent += base.Execute;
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
        Vector2 targetPosition;

        if(GetData().spawnOnPlayer)
        {
            targetPosition = PlayerController.instance.GetPlayerPosition();
        }

        else if(DeviceHandler.instance.IsGamePad())
        {
            targetPosition = BulletTimeSwitcher.instance.GetBulletTimeTooltipPosition();
        }

        else
        {
            targetPosition = DeviceHandler.instance.GetMousePosition();
        }

        GameObject AOE = GameObject.Instantiate(GetData().AOEPrefab, targetPosition, Quaternion.identity);

        if(GetData().attachToPlayer)
        {
            AOE.transform.SetParent(PlayerController.instance.GetPlayerTransform());
        }

        // Rotate it accordingly
        if(GetData().rotateToTarget)
        {
            Vector2 targetDirection = DeviceHandler.instance.GetAimDirection();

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
            BulletTimeSwitcher.exitBulletTimeEvent -= CreateAOE;
            BulletTimeSwitcher.exitBulletTimeEvent -= base.Execute;
        }
    }


    public new AOECardSO GetData()
    {
        return this.dataSO as AOECardSO;
    }
}
