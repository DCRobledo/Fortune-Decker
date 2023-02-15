using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    

    [Header("Coroutine Service")]

    [SerializeField]
    private GameObject coroutineHandlerPrefab;


    


    private void Awake() 
    {
        instance = this;
    }


    



    public void ExitGame()
    {
        Application.Quit();
    }




    public CoroutineHandler CreateCoroutineHandler(IEnumerator coroutine, float duration)
    {
        GameObject coroutineHandler = GameObject.Instantiate(coroutineHandlerPrefab, this.transform);

        CoroutineHandler coroutineComponent = coroutineHandler.GetComponent<CoroutineHandler>();

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }
}
