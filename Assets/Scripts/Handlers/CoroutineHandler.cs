using System.Collections;

using UnityEngine;

public class CoroutineHandler : ICoroutineService
{
    public CoroutineRunner RunCoroutine(IEnumerator coroutine)
    {
        CoroutineRunner coroutineComponent = CreateCoroutineRunner(coroutine.ToString());

        coroutineComponent.RunCoroutine(coroutine);

        return coroutineComponent;
    }

    public CoroutineRunner RunCoroutine(IEnumerator coroutine, float duration)
    {
        CoroutineRunner coroutineComponent = CreateCoroutineRunner(coroutine.ToString());

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }

    private CoroutineRunner CreateCoroutineRunner(string coroutineName)
    {
        GameObject coroutineRunner = new GameObject();

        coroutineRunner.name = coroutineName;

        return coroutineRunner.AddComponent<CoroutineRunner>();
    }
}
