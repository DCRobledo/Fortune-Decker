using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;


    private void Awake() 
    {
        instance = this;

        ServiceLocator.instance.SetService<ICoroutineService>(new CoroutineHandler());
        ServiceLocator.instance.SetService<IPauseService>(new PauseSwitcher());
    }
}