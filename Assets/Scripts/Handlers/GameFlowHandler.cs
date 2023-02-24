using UnityEngine;

public class GameFlowHandler : IGameFlowService
{
    public void OnStartGame()
    {
        ServiceLocator.instance.GetService<IAudioService>().FadeInSound("regular_music", 2f);
    }

    public void OnEndGame()
    {
        // TODO
        throw new System.NotImplementedException();
    }

    public void OnExitGame()
    {
        Application.Quit();
    }
}
