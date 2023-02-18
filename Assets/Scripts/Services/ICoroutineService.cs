using System.Collections;

public interface ICoroutineService
{
    public CoroutineRunner RunCoroutine(IEnumerator coroutine, float duration);
}