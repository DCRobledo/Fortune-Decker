using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

using WSWhitehouse.TagSelector;

[DisallowMultipleComponent]
public class InteractableTrigger : MonoBehaviour
{
    [SerializeField] [TagSelector(UseDefaultTagFieldDrawer = true)]
    private List<String> allowedTags = new List<String>();

    [SerializeField]
    private bool deactivateOnEnter;

    [SerializeField]
    private bool deactivateOnExit;

    [Header("Trigger Events")]

    [SerializeField]
    private UnityEvent onTriggerEnterEvent;

    [SerializeField]
    private UnityEvent onTriggerExitEvent;


    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(allowedTags.Count > 0)
        {
            if(allowedTags.Contains(other.gameObject.tag))
            {
                onTriggerEnterEvent?.Invoke();

                if(deactivateOnEnter)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }

        else
        {
            onTriggerEnterEvent?.Invoke();

            if(deactivateOnEnter)
            {
                this.gameObject.SetActive(false);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
        if(allowedTags.Count > 0)
        {
            if(allowedTags.Contains(other.gameObject.tag))
            {
                onTriggerExitEvent?.Invoke();

                if(deactivateOnExit)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }

        else
        {
            onTriggerExitEvent?.Invoke();

            if(deactivateOnExit)
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}
