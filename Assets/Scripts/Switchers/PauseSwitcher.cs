using System;
using System.Collections.Generic;
using UnityEngine;

public class PauseSwitcher : IPauseService
{
    private bool isGamePaused;

    public static Action pauseEvent;
    public static Action unPauseEvent;

    public void Pause(bool showUI = false)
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

    public void UnPause()
    {
        if(UIController.instance.IsPageOnTopOfStack(UIType.PAUSE))
        {
            // Hide pause UI
            UIController.instance.PopPage();
        }

        // Unpause game loop
        if(!UIController.instance.IsUIActive())
        {
            UnPauseGameLoop();
        }
    }

    public void PauseGameLoop()
    {
        Time.timeScale = 0f;

        pauseEvent?.Invoke();

        isGamePaused = true;
    }

    public void UnPauseGameLoop()
    {
        Time.timeScale = 1f;

        unPauseEvent?.Invoke();

        isGamePaused = false;
    }


    public bool IsGamePaused()
    {
        return this.isGamePaused;
    }
}
