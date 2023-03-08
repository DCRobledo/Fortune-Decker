using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyGraphics : EntityGraphics
{
    private AIPath aiPath;
    // Start is called before the first frame update
    void Start()
    {
        aiPath = GetComponent<AIPath>();
    }

    // Update is called once per frame
    void Update()
    {
        SetMovingAnimation(PrioritizeVerticalAnimation(aiPath.desiredVelocity));
    }

    private Vector2 PrioritizeVerticalAnimation(Vector2 movingDirection)
    {
        Vector2 animationDirection = new Vector2(movingDirection.x, movingDirection.y);
        if (movingDirection.x - movingDirection.y < Mathf.Epsilon)
        {
            animationDirection.x = 0;
        }
        return animationDirection;
    }

    public void InitializeEnemyGraphics(EnemySO enemySO)
    {
        
    }
}
