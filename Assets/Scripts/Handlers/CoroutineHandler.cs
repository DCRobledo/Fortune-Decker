using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineHandler : MonoBehaviour
{
    private Coroutine coroutine;

    public void RunCoroutine(IEnumerator coroutine, float duration)
    {  
        this.coroutine = StartCoroutine(coroutine);

        Destroy(this.gameObject, duration);
    }
}
