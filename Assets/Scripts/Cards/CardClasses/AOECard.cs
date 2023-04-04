using UnityEngine;

[System.Serializable]
public class AOECard : Card
{
    private IDeviceService deviceService;
    private IBulletTimeService bulletTimeService;


    public AOECard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        deviceService = ServiceLocator.instance.GetService<IDeviceService>();
        bulletTimeService = ServiceLocator.instance.GetService<IBulletTimeService>();

        base.Init();
    }


    public override void Execute()
    {
        if(!GetData().spawnOnPlayer /*&& deviceService.IsGamepad()*/)
        {
            bulletTimeService.EnterBulletTime();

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

        else if(deviceService.IsGamepad())
        {
            targetPosition = bulletTimeService.GetBulletTimeTooltipPosition();
        }

        else
        {
            targetPosition = deviceService.GetMousePosition();
        }

        GameObject AOE = ObjectPoolController.instance.GetPool(ObjectPoolType.AOE).GetObject(targetPosition);


        if(GetData().attachToPlayer)
        {
            AOE.transform.SetParent(PlayerController.instance.GetPlayerTransform());
        }

        // Rotate it accordingly
        if(GetData().rotateToTarget)
        {
            Vector2 targetDirection = deviceService.GetAimDirection();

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
        AOE.GetComponent<AOECollisions>().Init
        (
            GetData().isTrigger,
            delegate { AOE.GetComponent<Animator>().SetTrigger("activate"); },
            GetData().damage,
            GetData().speedModifier
        );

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
