using System;
using System.Collections;

using UnityEngine;

public class BulletTimeSwitcher : IBulletTimeService
{
    private bool isBulletTimeOn;

    private float bulletTimeLimit = 3f;

    private ICoroutineService coroutineService;

    private GameObject bulletTimeGO;
    private BulletTimeRunner bulletTimeRunner;

    public static Action enterBulletTimeEvent;
    public static Action exitBulletTimeEvent;


    public BulletTimeSwitcher()
    {
        coroutineService = ServiceLocator.instance.GetService<ICoroutineService>();
    }


    public void EnterBulletTime()
    {
        // Spawn tooltip
        bulletTimeGO = new GameObject();
        bulletTimeRunner = bulletTimeGO.AddComponent<BulletTimeRunner>();
        bulletTimeRunner.CreateBulletTimeTooltip();

        // Slow Down Game
        Time.timeScale = 0.25f;

        // Start Timer
        coroutineService.RunCoroutine(BulletTimeTimer());

        // Invoke event
        enterBulletTimeEvent?.Invoke();

        isBulletTimeOn = true;
    }

    public void ExitBulletTime()
    {
        Debug.Log("Hello");
        if(isBulletTimeOn)
        {
            //Destroy bullet time tooltip
            bulletTimeRunner.DestroyBulletTimeTooltip();

            // Return to normal game pace
            Time.timeScale = 1f;

            // Invoke event
            exitBulletTimeEvent?.Invoke();

            isBulletTimeOn = false;
        }
    }


    private IEnumerator BulletTimeTimer()
    {
        // We divide the time limit by 4 because we have already slowed down the game loop by 4
        yield return new WaitForSeconds(bulletTimeLimit / 4f);

        ExitBulletTime();
    }


    public Vector3 GetBulletTimeTooltipPosition()
    {
        return bulletTimeRunner.GetBulletTimeTooltipPosition();
    }

    public bool IsBulletTimeOn()
    {
        return this.isBulletTimeOn;
    }
}
