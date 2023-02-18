using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameFlowHandler : MonoBehaviour
{
    public static GameFlowHandler instance;


    private void Awake() 
    {
        instance = this;
    }
    

    public void OnExitGame()
    {
        Application.Quit();
    }
}
