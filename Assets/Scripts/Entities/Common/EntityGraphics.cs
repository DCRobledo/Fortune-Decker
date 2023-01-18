using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class EntityGraphics : MonoBehaviour
{
    private Animator animator;

    private void Awake() 
    {
        this.animator = this.GetComponent<Animator>();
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
        if(value != 0.0f)
        {
            animator.SetFloat(name, value);
        }
    }
}
