using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOECollisions : EntityCollisions
{
    private int damage;

    private float speedModifier;

    public void Init(bool isTrigger, CollisionDelegate collisionDelegate, int damage, float speedModifier)
    {
        this.damage = damage;

        this.speedModifier = speedModifier;

        base.Init(isTrigger, collisionDelegate);
    }

    public override int GetDamage()
    {
        return this.damage;
    }

    public override float GetSpeedModifier()
    {
        return this.speedModifier;
    }
}
