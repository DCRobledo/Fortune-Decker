using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineHandler : ICoroutineService
{
    public CoroutineRunner RunCoroutine(IEnumerator coroutine, float duration)
    {
        GameObject coroutineRunner = new GameObject();

        CoroutineRunner coroutineComponent = coroutineRunner.AddComponent<CoroutineRunner>();

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }
}
