using UnityEngine;
using Cinemachine;

public class GameFlowHandler : IGameFlowService
{
    private bool isGameStarted;


    public void OnStartSequence()
    {   
        // Move player to origin
        PlayerController.instance.SetPlayerPosition(Vector3.zero);

        // Move camera follow to origin
        GameObject.Find("cameraFollow").transform.position = Vector3.zero;

        // Play music 
        ServiceLocator.instance.GetService<IAudioService>().FadeInSound("regular_music", 2f);
        
        // Activate start menu
        UIController.instance.PushPage(UIType.START_MENU);

        // Activate start collider
        GameController.instance.SetStartColliderActive(true);

        // Activate start card
        GameController.instance.SetStartCardActive(true);
    }

    public void OnStartGame(bool byPassStartSequence = false)
    {
        if(byPassStartSequence)
        {
            // Play music 
            ServiceLocator.instance.GetService<IAudioService>().FadeInSound("regular_music", 2f);
        }

        else
        {
            // Deactivate start menu
            UIController.instance.GetUIPage(UIType.START_MENU).GetComponent<Animator>().SetTrigger("deactivate");
        }

        // Deactivate start collider
        GameController.instance.SetStartColliderActive(false);

        // Deactivate start card
        GameController.instance.SetStartCardActive(false);

        isGameStarted = true;
    }


    public void OnEndGame()
    {
        isGameStarted = false;

        // Move player to origin
        PlayerController.instance.SetPlayerPosition(Vector3.zero);

        // Move camera follow to origin
        GameObject.Find("cameraFollow").transform.position = Vector3.zero;

        // Activate start collider
        GameController.instance.SetStartColliderActive(true);

        // Activate retry and exit cards
        GameController.instance.SetRetryCardActive(true);
        GameController.instance.SetExitCardActive(true);
    }

    public void OnEndSequence(bool isWin, int numOfCards)
    {
        // Play game over music
        ServiceLocator.instance.GetService<IAudioService>().FadeOutSound("regular_music", 2f);
        ServiceLocator.instance.GetService<IAudioService>().FadeInSound("game_over_music", 2f);

        // Activate end menu
        UIController.instance.PushPage(UIType.END_MENU);

        // Set End Menu elements
        EndMenuUI.instance.OnGameOver(isWin, numOfCards);
    }


    public void OnRetryAndExitSequence(bool isExit)
    {
        // Fade Out game over music
        ServiceLocator.instance.GetService<IAudioService>().FadeOutSound("game_over_music", 2f);

        // Set end menu animator parameter
        UIController.instance.GetUIPage(UIType.END_MENU).GetComponent<Animator>().SetTrigger(isExit ? "exit" : "retry");
    }

    public void OnRetry()
    {
        // Deactivate start collider
        GameController.instance.SetStartColliderActive(false);

        // Deactivate retry and exit cards
        GameController.instance.SetRetryCardActive(false);
        GameController.instance.SetExitCardActive(false);

        // Start new game
        OnStartSequence();
    }

    public void OnExitGame()
    {
        Application.Quit();
    }


    public bool IsGameStarted()
    {
        return this.isGameStarted;
    }
}
