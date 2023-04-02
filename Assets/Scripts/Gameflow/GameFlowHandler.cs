using UnityEngine;
using UnityEngine.SceneManagement;
using Cinemachine;

public class GameFlowHandler : IGameFlowService
{
    private bool isGameStarted;


    public void OnStartSequence()
    {   
        // Set camera to LookAtOrigin
        ServiceLocator.instance.GetService<ICameraService>().SwitchToCamera("VC_LookAtOrigin");

        // Move player to origin
        PlayerController.instance.SetPlayerPosition(Vector3.zero);

        // Play music 
        ServiceLocator.instance.GetService<IAudioService>().FadeInSound("regular_music", 2f);
        
        // Activate start menu
        UIController.instance.PushPage(UIType.START_MENU);

        // Activate start collider
        GameController.instance.SetStartColliderActive(true);

        // Activate start card
        GameController.instance.SetStartCardActive(true);

        // Make player look down
        PlayerController.instance.GetPlayerComponent<PlayerGraphics>().SetMovingAnimation(new Vector2(0, -1f));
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

        // Set camera to FollowPlayer
        ServiceLocator.instance.GetService<ICameraService>().SwitchToCamera("VC_FollowPlayer");

        isGameStarted = true;
    }


    public void OnEndGame()
    {
        isGameStarted = false;

        // Activate player sprite renderer
        PlayerController.instance.GetPlayerComponent<PlayerGraphics>().SetSpriteRendererActive(true, true);

        // Stop player win animation
        PlayerController.instance.GetPlayerComponent<Animator>().Play("BT_Idle");

        // Set camera to LookAtOrigin
        ServiceLocator.instance.GetService<ICameraService>().SwitchToCamera("VC_LookAtOrigin");

        // Move player to origin
        PlayerController.instance.SetPlayerPosition(Vector3.zero);

        // Enable input
        ServiceLocator.instance.GetService<IInputService>().OnEnableInput();

        // Activate start collider
        GameController.instance.SetStartColliderActive(true);

        // Activate retry and exit cards
        GameController.instance.SetRetryCardActive(true);
        GameController.instance.SetExitCardActive(true);

        // Clear object pools
        ObjectPoolController.instance.ClearAllPools();

        // Destroy all enemies
        EnemyController.instance.DestroyAllEnemies();
    }

    public void OnEndSequence(bool isWin)
    {
        // Play game over music
        ServiceLocator.instance.GetService<IAudioService>().FadeOutSound("regular_music", 2f);
        ServiceLocator.instance.GetService<IAudioService>().FadeInSound(isWin ? "win_music" : "game_over_music", 2f);

        // Activate end menu
        UIController.instance.PushPage(UIType.END_MENU);

        // Set End Menu elements
        EndMenuUI.instance.OnGameOver(isWin, CardController.instance.GetNumOfCards());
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

        // Clear services
        ServiceLocator.instance.ClearServices();

        // Start new game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnExitGame()
    {
        Application.Quit();
    }


    public void SetIsGameStarted(bool isGameStarted)
    {
        this.isGameStarted = isGameStarted;
    }


    public bool IsGameStarted()
    {
        return this.isGameStarted;
    }
}
