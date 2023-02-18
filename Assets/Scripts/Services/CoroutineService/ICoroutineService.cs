using System.Collections;
using UnityEngine;

public interface ICoroutineService
{
    public CoroutineHandler RunCoroutine(IEnumerator coroutine, float duration);
}