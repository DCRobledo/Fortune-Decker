using System;
using System.Collections.Generic;

using UnityEngine;

using WSWhitehouse.TagSelector;

[DisallowMultipleComponent]
[RequireComponent(typeof(PolygonCollider2D), typeof(SpriteRenderer))]
public class EntityCollisions : MonoBehaviour
{
    protected PolygonCollider2D polygonCollider2D;

    protected SpriteRenderer spriteRenderer;

    protected List<Vector2> shape = new List<Vector2>();


    [SerializeField] [TagSelector(UseDefaultTagFieldDrawer = true)]
    protected List<String> canCollideWith = new List<String>();

    [SerializeField]
    protected bool adaptColliderToAnimations;


    public delegate void CollisionDelegate();

    protected Action<GameObject> collisionEvent;



    protected virtual void Start()
    {
        this.polygonCollider2D = this.GetComponent<PolygonCollider2D>();
        this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    }

    public void Init(bool isTrigger, CollisionDelegate collisionDelegate)
    {
        Start();

        ChangeColliderType(isTrigger);

        SubscribeDelegate(collisionDelegate);
    }


    protected virtual void LateUpdate() 
    {
        if(adaptColliderToAnimations)
        {
            spriteRenderer.sprite.GetPhysicsShape(0, shape);
        
            polygonCollider2D.SetPath(0, shape);
        }
    }


    private void OnDisable() 
    {
        collisionEvent = null;
    }


    protected void OnCollisionEnter2D(Collision2D other)
    {
        if(canCollideWith.Contains(other.gameObject.tag))
        {
            collisionEvent?.Invoke(other.gameObject);
        }
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if(canCollideWith.Contains(other.tag))
        {
            collisionEvent?.Invoke(other.gameObject);
        }
    }


    public void SubscribeDelegate(CollisionDelegate collisionDelegate)
    {
        collisionEvent += delegate { collisionDelegate(); };
    }

    public void UnSubscribeDelegate(CollisionDelegate collisionDelegate)
    {
        collisionEvent -= delegate { collisionDelegate(); };
    }

    public void ChangeColliderType(bool isTrigger)
    {
        this.polygonCollider2D.isTrigger = isTrigger;
    }

    public virtual int GetDamage() 
    {
        return 0;
    }

    public virtual float GetSpeedModifier() 
    {
        return 1f;
    }
}
