using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletTimeRunner : MonoBehaviour
{
    private GameObject bulletTimeTooltip;

    public void CreateBulletTimeTooltip()
    {
       bulletTimeTooltip = Instantiate(GameController.instance.GetBulletTimeTooltipPrefab(), PlayerController.instance.GetPlayerPosition(), Quaternion.identity);
    }

    public void DestroyBulletTimeTooltip()
    {
        Destroy(bulletTimeTooltip);
    }

    public Vector3 GetBulletTimeTooltipPosition()
    {
        if(bulletTimeTooltip != null)
        {
            return bulletTimeTooltip.transform.position;
        }

        return Vector3.zero;
    }
}
