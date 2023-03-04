using UnityEngine;
using Cinemachine;

public class GameFlowHandler : IGameFlowService
{
    private bool isGameStarted;

    public void OnStartSequence()
    {   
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

        // Move camera to origin
        Camera.main.gameObject.transform.position = Vector3.zero;
        Camera.main.gameObject.GetComponent<CinemachineBrain>().ActiveVirtualCamera.VirtualCameraGameObject.transform.position = Vector3.zero;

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
        // ServiceLocator.instance.GetService<IAudioService>().FadeInSound("game_over_music", 2f);

        // Activate end menu
        UIController.instance.PushPage(UIType.END_MENU);

        // Set End Menu elements
        EndMenuUI.instance.OnGameOver(isWin, numOfCards);
    }

    public void OnRetry()
    {
        // TODO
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
