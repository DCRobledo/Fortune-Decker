using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileCollisions : MonoBehaviour
{
    private bool isPlayerProjectile = true;

    private int pierceCharges;


    public void Init(bool isPlayerProjectile, int pierceCharges)
    {
        this.isPlayerProjectile = isPlayerProjectile;
        this.pierceCharges = pierceCharges;
    }


    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(isPlayerProjectile)
        {
            if(other.tag.Equals("Enemy"))
            {
                CheckCollision();
            }
        }

        else
        {
            if(other.tag.Equals("Player"))
            {
                CheckCollision();
            }
        }
    }

    private void CheckCollision()
    {
        if(pierceCharges <= 0)
        {
            Destroy(this.gameObject);
        }
        
        pierceCharges--; 
    }
}
