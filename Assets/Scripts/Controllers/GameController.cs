using System;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    private bool isGamePaused;

    public Action pauseEvent;
    public Action unPauseEvent;


    private void Awake() 
    {
        instance = this;
    }


    public void Pause(bool UI = false)
    {
        if(UI)
        {
            // Check for toggle
            if(UIController.instance.IsUIActive(UIType.PAUSE))
            {
                UnPause(true);
            }

            else
            {
                // Show pause UI
                UIController.instance.ToggleUI(UIType.PAUSE, true);

                // Pause game loop
                PauseGameLoop(true);
            }
        }

        else
        {
            // Pause game loop
            PauseGameLoop(true);
        }
    }

    public void UnPause(bool UI = false)
    {
        if(UI)
        {
            // Hide pause UI
            UIController.instance.ToggleUI(UIType.PAUSE, false);
        }

        if(!UIController.instance.IsUIActive(UIType.LEVEL_UP))
        {
            // Unpause game loop
            PauseGameLoop(false);
        }
    }

    private void PauseGameLoop(bool pause)
    {
        if(pause)
        {
            Time.timeScale = 0f;

            pauseEvent?.Invoke();

            isGamePaused = true;
        }

        else
        {
            Time.timeScale = 1f;

            unPauseEvent?.Invoke();

            isGamePaused = false;
        }
    }


    public bool IsGamePaused()
    {
        return this.isGamePaused;
    }
}
