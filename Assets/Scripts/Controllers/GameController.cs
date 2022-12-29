using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController instance;

    private bool isGamePaused;


    private void Awake() 
    {
        instance = this;
    }


    public void Pause()
    {
        Time.timeScale = 0f;

        isGamePaused = true;
    }

    public void UnPause()
    {
        Time.timeScale = 1f;

        isGamePaused = true;
    }

    public bool IsGamePaused()
    {
        return this.isGamePaused;
    }
}
