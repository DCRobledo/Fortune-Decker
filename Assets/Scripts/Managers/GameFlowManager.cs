using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager instance;


    private void Awake() 
    {
        instance = this;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
