using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemy : IEnemy
{
    public BasicEnemy()
    {
        Debug.Log("New Basic Enemy created");
    }

    public void Attack()
    {
        Debug.Log("Basic enemy attack");
    }
}
