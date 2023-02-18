using System.Collections;

public interface ICoroutineService
{
    public CoroutineHandler RunCoroutine(IEnumerator coroutine, float duration);
}