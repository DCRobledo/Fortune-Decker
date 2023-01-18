using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PolygonCollider2D), typeof(SpriteRenderer))]
public class AOECollisions : MonoBehaviour
{
    private PolygonCollider2D polygonCollider2D;

    private SpriteRenderer spriteRenderer;

    private List<Vector2> shape = new List<Vector2>();

    private bool activateOnCollision;


    public void Init(bool shouldCollide, bool activateOnCollision)
    {
        this.polygonCollider2D = this.GetComponent<PolygonCollider2D>();
        this.spriteRenderer = this.GetComponent<SpriteRenderer>();

        polygonCollider2D.isTrigger = !shouldCollide;

        this.activateOnCollision = activateOnCollision;
    }

    private void LateUpdate() 
    {
        // Adapt collider shape to sprite
        spriteRenderer.sprite.GetPhysicsShape(0, shape);
        polygonCollider2D.SetPath(0, shape);
    }


    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(activateOnCollision && other.tag.Equals("Enemy"))
        {
            this.GetComponent<Animator>().SetTrigger("activate");
        }
    }
}
