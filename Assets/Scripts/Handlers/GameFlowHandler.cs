using System.Collections;
using System.Collections.Generic;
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
