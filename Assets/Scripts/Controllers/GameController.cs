using System;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    public bool isGamePaused;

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
            if(isGamePaused)
            {
                UnPause(true);
            }

            else
            {
                // Show pause UI
            
                // Pause game loop
                Time.timeScale = 0f;

                pauseEvent?.Invoke();

                isGamePaused = true;
            }
        }

        else
        {
            // Pause game loop
            Time.timeScale = 0f;

            pauseEvent?.Invoke();

            isGamePaused = true;
        }
    }

    public void UnPause(bool UI = false)
    {
        if(UI)
        {
            // Hide pause UI

        }

        // Unpause game loop
        Time.timeScale = 1f;

        unPauseEvent?.Invoke();

        isGamePaused = false;
    }

    public bool IsGamePaused()
    {
        return this.isGamePaused;
    }
}
