using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public class EntityGraphics : MonoBehaviour
{
    protected Animator animator;

    protected SpriteRenderer spriteRenderer;
    protected SpriteRenderer[] childrenSpriteRenderers;

    private void Awake() 
    {
        this.animator = this.GetComponent<Animator>();
        this.spriteRenderer = this.GetComponent<SpriteRenderer>();
        this.childrenSpriteRenderers = this.GetComponentsInChildren<SpriteRenderer>();
    }

    public void SetMovingAnimation(Vector2 movingDirection)
    {
        if(movingDirection != Vector2.zero)
        {
            SetAnimatorFloat("horizontal", movingDirection.normalized.x);
            SetAnimatorFloat("vertical", movingDirection.normalized.y);
        }
        SetAnimatorBool("isMoving", movingDirection != Vector2.zero);
    }

    public void SetAnimatorBool(string name, bool value)
    {
        animator.SetBool(name, value);
    }

    public void SetAnimatorTrigger(string name)
    {
        animator.SetTrigger(name);
    }

    public void SetAnimatorFloat(string name, float value)
    {
        animator.SetFloat(name, value);
    }

    public virtual void AnimationEventDestroy()
    {
        Destroy(this.gameObject);
    }

    public virtual void AnimationEventDisable()
    {
        this.gameObject.SetActive(false);
    }

    public void SetSpriteRendererActive(bool setActive, bool recursive = false)
    {
        spriteRenderer.enabled = setActive;

        if(recursive)
        {
            foreach(SpriteRenderer childSpriteRenderer in childrenSpriteRenderers)
            {
                childSpriteRenderer.enabled = setActive;
            }
        }
    }
}
