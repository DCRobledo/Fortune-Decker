using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


[RequireComponent(typeof(CanvasGroup))]
[System.Serializable]
public class UIPage : MonoBehaviour
{
    private RectTransform rectTransform;

    private CanvasGroup canvasGroup;

    [SerializeField]
    private bool exitOnNewPage;

    [Header("Push/Pop Events")]

    [SerializeField]
    private UnityEvent pushEvent;
    [SerializeField]
    private UnityEvent popEvent;


    private void Awake() 
    {
        this.rectTransform = this.GetComponent<RectTransform>();
        this.canvasGroup = this.GetComponent<CanvasGroup>();
    }


    public void Enter()
    {
        pushEvent?.Invoke();
    }

    public void Exit()
    {
        popEvent?.Invoke();
    }


    public bool ShouldExitOnNewPage()
    {
        return this.exitOnNewPage;
    }
}
