using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileMovement : EntityMovement
{
    private Vector2 targetDirection;


    public void Init(Vector2 targetDirection, int speed)
    {
        this.targetDirection = targetDirection;
        this.speed = speed;
    }


    private void Start()
    {
        // Set rotation based on target direction
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan(targetDirection.y / targetDirection.x) * Mathf.Rad2Deg);

        // Flip if necessary
        if(targetDirection.x < 0) 
        {
            Vector3 scale = this.transform.localScale;

            scale.x *= -1;

            this.transform.localScale = scale;
        }

        // Normalize target direction
        targetDirection.Normalize();

        // Move
        base.Move(targetDirection.x, targetDirection.y);
    }
}
