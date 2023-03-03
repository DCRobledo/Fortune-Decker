using UnityEngine;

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
        // TODO
        throw new System.NotImplementedException();
    }

    public void OnEndSequence()
    {
        // TODO
        throw new System.NotImplementedException();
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
