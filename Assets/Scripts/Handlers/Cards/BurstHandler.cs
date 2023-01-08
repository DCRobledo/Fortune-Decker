using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurstHandler : MonoBehaviour
{
    public static BurstHandler instance;

    private ShootCardSO data;

    private Coroutine burstCoroutine;
    private Coroutine delayCoroutine;

    private bool isActive = false;
    private bool canShoot = true;


    private void Awake() 
    {
        instance = this;
    }

    public void HandleBurst(ShootCardSO data)
    {
        this.data = data;

        if(!isActive)
        {
            burstCoroutine = StartCoroutine(Burst());
        }
    }


    private void Update() 
    {
        if(isActive && canShoot)
        {
            ShootProjectile();

            if(delayCoroutine != null)
            {
                StopCoroutine(delayCoroutine);
            }

            delayCoroutine = StartCoroutine(Delay());
        }
    }

    private void ShootProjectile()
    {
        // Instantiate the projectile
        GameObject projectile = GameObject.Instantiate(data.projectilePrefab, PlayerController.instance.GetPlayerTransform());

        // Change its sprite
        projectile.GetComponent<SpriteRenderer>().sprite = data.projectileSprite;

        // Initialize its components
        projectile.GetComponent<ProjectileCollisions>().Init(true, data.pierceCharges);
        projectile.GetComponent<ProjectileMovement>().Init(PlayerController.instance.GetAimDirection(), (int) data.speed,  (int) data.range);
    }


    private IEnumerator Burst()
    {
        isActive = true;

        canShoot = true;

        yield return new WaitForSeconds(data.burstDuration);

        isActive = false;

        StopBurst();
    }

    private IEnumerator Delay()
    {
        canShoot = false;

        yield return new WaitForSeconds(data.delayBetweenProjectiles);

        canShoot = true;
    }

    private void StopBurst()
    {
        if(burstCoroutine != null)
        {
            StopCoroutine(burstCoroutine);
        }

        if(delayCoroutine != null)
        {
            StopCoroutine(delayCoroutine);
        }
    }


    public bool IsActive()
    {
        return this.isActive;
    }
}
