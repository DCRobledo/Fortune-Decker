using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOECollisions : EntityCollisions
{
    private int damage;

    public void Init(bool isTrigger, CollisionDelegate collisionDelegate, int damage)
    {
        this.damage = damage;

        base.Init(isTrigger, collisionDelegate);
    }

    public override int GetDamage()
    {
        return this.damage;
    }
}
