using UnityEngine;

public class GameFlowHandler : IGameFlowService
{
    public void OnStartGame()
    {
        // TODO
        throw new System.NotImplementedException();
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
