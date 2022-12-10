using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : EntityActions
{
    [Header("PLACEHOLDER")]

    [SerializeField]
    private GameObject projectilePrefab;

    public void UseCard()
    {
        // PLACEHOLDER
        GameObject projectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);
        projectile.GetComponent<ProjectileMovement>().SetTargetDirection(PlayerController.instance.GetAimDirection());
    }
}
