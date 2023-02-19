using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    private IGameFlowService gameFlowService;


    private void Awake() 
    {
        instance = this;

        ServiceLocator.instance.SetService<ICoroutineService>(new CoroutineHandler());

        ServiceLocator.instance.SetService<IPauseService>(new PauseSwitcher());

        ServiceLocator.instance.SetService<IGameFlowService>(new GameFlowHandler());
    }

    private void Start() 
    {
        this.gameFlowService = ServiceLocator.instance.GetService<IGameFlowService>();
    }


    public void StartGame()
    {
        gameFlowService?.OnStartGame();
    }

    public void EndGame()
    {
        gameFlowService?.OnEndGame();
    }

    public void ExitGame()
    {
        gameFlowService?.OnExitGame();
    }
}