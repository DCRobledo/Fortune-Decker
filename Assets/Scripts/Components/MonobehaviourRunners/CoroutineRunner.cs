using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineRunner : MonoBehaviour
{
    private Coroutine coroutine;

    private bool checkForStop;

    private void Update() 
    {
        if (checkForStop && coroutine == null)
        {
            Destroy(this.gameObject);
        }
    }

    public void RunCoroutine(IEnumerator coroutine)
    {  
        this.coroutine = StartCoroutine(coroutine);

        checkForStop = true;
    }

    public void RunCoroutine(IEnumerator coroutine, float duration)
    {  
        this.coroutine = StartCoroutine(coroutine);

        Destroy(this.gameObject, duration);
    }
}
