using System.Collections;
using UnityEngine;

public class AudioHandler : IAudioService
{
    private ICoroutineService coroutineService;


    public AudioHandler()
    {
        coroutineService = ServiceLocator.instance.GetService<ICoroutineService>();
    }


    public void PlaySound(string name)
    {
        AudioController.instance.GetSound(name)?.GetSource().Play();
    }

    public void StopSound(string name)
    {
        AudioController.instance.GetSound(name)?.GetSource().Stop();
    }


    public void PauseSound(string name)
    {
        AudioController.instance.GetSound(name)?.GetSource().Pause();
    }

    public void UnPauseSound(string name)
    {
        AudioController.instance.GetSound(name)?.GetSource().UnPause();
    }


    public void FadeInSound(string name, float duration)
    {
        Sound mySound = AudioController.instance.GetSound(name);

        if(mySound != null)
        {
            coroutineService.RunCoroutine(FadeInCoroutine(mySound, duration), duration);
        }
    }

    public void FadeOutSound(string name, float duration)
    {
        Sound mySound = AudioController.instance.GetSound(name);

        if(mySound != null)
        {
            coroutineService.RunCoroutine(FadeOutCoroutine(mySound, duration), duration);
        }
    }


    private IEnumerator FadeInCoroutine(Sound sound, float duration)
    {
        sound.GetSource().Play();

        float currentTime = 0;
        float start = sound.GetSource().volume;

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;

            sound.GetSource().volume = Mathf.Lerp(0, start, currentTime / duration);

            yield return null;
        }

        yield break;
    }

    private IEnumerator FadeOutCoroutine(Sound sound, float duration)
    {
        float currentTime = 0;
        float start = sound.GetSource().volume;

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            sound.GetSource().volume = Mathf.Lerp(start, 0, currentTime / duration);
            yield return null;
        }

        sound.GetSource().Stop();

        yield break;
    }
}
