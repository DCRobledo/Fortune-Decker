using UnityEngine;

public class ProjectileMovement : EntityMovement
{
    private int range;

    private Vector2 initialPosition;

    private Vector2 targetDirection;


    public void Init(Vector2 targetDirection, int speed, int range)
    {
        this.targetDirection = targetDirection;
        this.speed = speed;
        this.range = range;
    }

    private void Update() 
    {
        if(range > 0)
        {
            CheckRange();
        }
    }

    private void OnEnable()
    {
        if(targetDirection != Vector2.zero)
        {
            MoveProjectile();
        }
    }


    private void MoveProjectile()
    {
        // Register initial position
        this.initialPosition = this.transform.position;

        // Set rotation based on target direction
        transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan(targetDirection.y / targetDirection.x) * Mathf.Rad2Deg);

        // Flip if necessary
        if(targetDirection.x < 0) 
        {
            Quaternion localRotation = this.transform.localRotation;

            localRotation.eulerAngles += new Vector3(0, 0 , 180);

            this.transform.localRotation = localRotation;
        }

        // Normalize target direction
        targetDirection.Normalize();

        // Move
        base.Move(targetDirection.x, targetDirection.y);
    }

    private void CheckRange()
    {
        // Destroy projectile if it has reached maximum range
        if(Mathf.RoundToInt(Vector2.Distance(initialPosition, this.transform.position)) > this.range)
        {
            ObjectPoolController.instance.GetPool(ObjectPoolType.PROJECTILES).EnqueueObject(this.gameObject);
        }
    }
}
