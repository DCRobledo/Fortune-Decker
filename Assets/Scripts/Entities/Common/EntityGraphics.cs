using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
}
