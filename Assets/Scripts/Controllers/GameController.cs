using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    private bool isGamePaused;

    [SerializeField][Range(0.2f, 5f)]
    private float bulletTimeLimit;

    public static Action pauseEvent;
    public static Action unPauseEvent;

    [SerializeField]
    private GameObject coroutineHandlerPrefab;

    public static Action enterBulletTimeEvent;
    public static Action exitBulletTimeEvent;


    private void Awake() 
    {
        instance = this;
    }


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
            PauseGameLoop(true);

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


    public void EnterBulletTime()
    {
        // Slow Down Game
        Time.timeScale = 0.25f;

        // Start Timer
        StartCoroutine(BulletTimeTimer());

        // Invoke event
        enterBulletTimeEvent?.Invoke();
    }

    public void ExitBulletTime()
    {
        // Return to normal game pace
        Time.timeScale = 1f;

        // Invoke event
        exitBulletTimeEvent?.Invoke();
    }

    private IEnumerator BulletTimeTimer()
    {
        // We divide the time limit by 4 because we have already slowed down the game loop by 4
        yield return new WaitForSeconds(bulletTimeLimit / 4f);

        UIController.instance.PopPage(UIType.BULLET_TIME);
    }


    public void ExitGame()
    {
        Application.Quit();
    }


    public bool IsGamePaused()
    {
        return this.isGamePaused;
    }

    public CoroutineHandler CreateCoroutineHandler(IEnumerator coroutine, float duration)
    {
        GameObject coroutineHandler = GameObject.Instantiate(coroutineHandlerPrefab, this.transform);

        CoroutineHandler coroutineComponent = coroutineHandler.GetComponent<CoroutineHandler>();

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }
}
