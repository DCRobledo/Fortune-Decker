using System;

using UnityEngine;

public class PauseHandler : IPauseService
{
    private bool isGamePaused;

    private IAudioService audioService;
    private IBulletTimeService bulletTimeService;

    public static Action pauseEvent;
    public static Action unPauseEvent;

    public PauseHandler()
    {
         
    }


    public void Pause(bool showUI = false)
    {
        if(bulletTimeService == null)
        {
            bulletTimeService = ServiceLocator.instance.GetService<IBulletTimeService>();
        }

        if(!bulletTimeService.IsBulletTimeOn())
        {
            // Check for toggle
            if(UIController.instance.IsPageOnTopOfStack(UIType.PAUSE))
            {
                UnPause();
            }

            else 
            {
                // Pause game loop
                PauseGameLoop();

                // Show pause UI
                if(showUI)
                {
                    UIController.instance.PushPage(UIType.PAUSE);
                }
            }
        }
    }

    public void UnPause()
    {
        if(UIController.instance.IsPageOnTopOfStack(UIType.PAUSE))
        {
            // Hide pause UI
            UIController.instance.PopPage();
        }

        // Unpause game loop
        if(!UIController.instance.IsPageOnTopOfStack(UIType.LEVEL_UP))
        {
            UnPauseGameLoop();
        }
    }

    public void PauseGameLoop()
    {
        Time.timeScale = 0f;

        pauseEvent?.Invoke();

        if(audioService == null)
        {
            audioService = ServiceLocator.instance.GetService<IAudioService>();
        }

        audioService.PlaySound("pause");

        isGamePaused = true;
    }

    public void UnPauseGameLoop()
    {
        Time.timeScale = 1f;

        unPauseEvent?.Invoke();

        if(audioService == null)
        {
            audioService = ServiceLocator.instance.GetService<IAudioService>();
        }

        audioService.PlaySound("unpause");

        isGamePaused = false;
    }


    public bool IsGamePaused()
    {
        return this.isGamePaused;
    }
}
