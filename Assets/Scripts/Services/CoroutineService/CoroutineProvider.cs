using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineProvider : ICoroutineService
{
    public CoroutineHandler RunCoroutine(IEnumerator coroutine, float duration)
    {
        GameObject coroutineHandler = new GameObject();

        CoroutineHandler coroutineComponent = coroutineHandler.AddComponent<CoroutineHandler>();

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }
}
