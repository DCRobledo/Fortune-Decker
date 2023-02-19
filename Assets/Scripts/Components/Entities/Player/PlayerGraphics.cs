using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGraphics : EntityGraphics
{
    private IInputService inputService;

    private void Start() 
    {
        inputService = ServiceLocator.instance.GetService<IInputService>();
    }

    private void Update() 
    {
        Vector2 movingDirection = inputService.GetMovingDirection();

        if(movingDirection != Vector2.zero)
        {
            SetAnimatorFloat("horizontal", movingDirection.normalized.x);
            SetAnimatorFloat("vertical", movingDirection.normalized.y);
        }
        
        SetAnimatorBool("isMoving", movingDirection != Vector2.zero);
    }
}
