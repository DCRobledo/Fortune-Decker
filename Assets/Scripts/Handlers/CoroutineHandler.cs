using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoroutineHandler : ICoroutineService
{
    public CoroutineRunner RunCoroutine(IEnumerator coroutine)
    {
        CoroutineRunner coroutineComponent = CreateCoroutineRunner();

        coroutineComponent.RunCoroutine(coroutine);

        return coroutineComponent;
    }

    public CoroutineRunner RunCoroutine(IEnumerator coroutine, float duration)
    {
        CoroutineRunner coroutineComponent = CreateCoroutineRunner();

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }

    private CoroutineRunner CreateCoroutineRunner()
    {
        GameObject coroutineRunner = new GameObject();

        return coroutineRunner.AddComponent<CoroutineRunner>();
    }
}
