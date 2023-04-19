using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class EntityMovement : MonoBehaviour
{
    [Header("Movement Settings")]

    [SerializeField] [Range(0, 100)]
    protected int speed = 50;

    private int maxSpeed = 100;

    [SerializeField] [Range(0f, 0.5f)]
    protected float smoothingFactor = .3f;

    [SerializeField] [Range(0, 1f)]
    protected float speedRandomRange = .2f;

    protected Vector2 movementVelocity;

    protected Vector2 velocity = Vector2.zero;

    protected Rigidbody2D rigidBody;


    private void Awake() 
    {
        this.rigidBody = this.GetComponent<Rigidbody2D>();
    }
    

    public virtual void Move(float x, float y) 
    {
        Vector2 smoothedVelocity = Vector2.SmoothDamp
        (
            movementVelocity,
            new Vector2(x, y),
            ref velocity,
            smoothingFactor
        );

        rigidBody.velocity = smoothedVelocity * speed;
    }

    public virtual void Dash() {}


    public virtual void SetSpeed(float speed)
    {
        if(speed <= maxSpeed)
        {
            this.speed = (int) speed;
        }
    }

    public virtual float GetSpeed()
    {
        return this.speed;
    }
}
