using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOECollisions : MonoBehaviour
{
    private bool shouldCollide;


    public void Init(bool shouldCollide)
    {
        this.shouldCollide = shouldCollide;

        InitCollider();
    }

    private void InitCollider()
    {
        this.GetComponent<PolygonCollider2D>().isTrigger = !shouldCollide;
    }
}
