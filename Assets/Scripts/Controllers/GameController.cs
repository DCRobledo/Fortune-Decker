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
    }

    private void Start() 
    {
        CoroutineLocator.SetCoroutineService(new CoroutineProvider());
    }
}