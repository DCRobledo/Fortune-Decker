using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerActions : EntityActions
{
    [Header("PLACEHOLDER")]

    [SerializeField]
    private GameObject projectilePrefab;

    public void UseCard()
    {
        // PLACEHOLDER
        GameObject projectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);
        projectile.GetComponent<ProjectileMovement>().SetTargetDirection(GetAimDirection());
    }

    private Vector2 GetAimDirection()
    {
        Camera mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        return mousePosition - this.transform.position;
    }
}
