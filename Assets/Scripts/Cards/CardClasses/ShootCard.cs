using System.Collections;

using UnityEngine;

[System.Serializable]
public class ShootCard : Card
{
    private CoroutineRunner burstHandler;

    private IDeviceService deviceService;

    public ShootCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        deviceService = ServiceLocator.instance.GetService<IDeviceService>();

        base.Init();
    }


    public override void Execute()
    {
        if(GetData().burstDuration > 0 && burstHandler == null)
        {
            burstHandler = ServiceLocator.instance.GetService<ICoroutineService>().RunCoroutine(Burst(), GetData().burstDuration);
        }

        else
        {
            for(int i = 0; i < GetData().projectiles; i++)
            {
                Shoot(i);
            }
        }

        base.Execute();
    }

    private void Shoot(int projectileIndex = 1)
    {
        // Get the projectile
        GameObject projectile = ObjectPoolController.instance.GetPool(ObjectPoolType.PROJECTILES).GetObject(PlayerController.instance.GetPlayerPosition(), false);

        // Change its sprite
        projectile.GetComponent<SpriteRenderer>().sprite = GetData().projectileSprite;

        // Initialize its components
        projectile.GetComponent<ProjectileCollisions>().Init(true, true, GetData().pierceCharges, GetData().damage);

        Vector3 targetDirection = Quaternion.Euler(0, 0, GetData().angle * (projectileIndex - 1)) * deviceService.GetAimDirection();
        projectile.GetComponent<ProjectileMovement>().Init(targetDirection, (int) GetData().speed, (int) GetData().range);

        // Activate the projectile
        projectile.SetActive(true);

        // Attach the particles
        if(GetData().cardParticles != null)
        {
            GameObject cardParticlesGO = SpawnParticles(projectile.transform).gameObject;

            foreach(ParticleSystem particleSystem in cardParticlesGO.GetComponentsInChildren<ParticleSystem>())
            {
                var particleSystemMain = particleSystem.main;

                particleSystemMain.startSpeed = (float) GetData().speed;
            }
        }
    }

    private IEnumerator Burst()
    {
        int loopProtector = 0;

        while(true)
        {
            if(loopProtector >= 1000)
            {
                Debug.LogWarning("[WARNING]: The game entered an infinite loop");
                break;
            }

            Shoot();

            loopProtector++;

            yield return new WaitForSeconds(GetData().delayBetweenProjectiles);
        }
    }


    public new ShootCardSO GetData()
    {
        return this.dataSO as ShootCardSO;
    }
}
