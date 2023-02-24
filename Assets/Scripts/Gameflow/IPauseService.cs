using System.Collections;

public interface IPauseService
{
    public void Pause(bool showUI = false);
    
    public void UnPause();

    public void PauseGameLoop();

    public void UnPauseGameLoop();

    public bool IsGamePaused();
}
