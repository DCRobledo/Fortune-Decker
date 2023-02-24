using System;

public interface IAudioService
{
    public void PlaySound(String name);
    public void StopSound(String name);

    public void PauseSound(String name);
    public void UnPauseSound(String name);

    public void FadeInSound(String name, float duration);
    public void FadeOutSound(String name, float duration);
}