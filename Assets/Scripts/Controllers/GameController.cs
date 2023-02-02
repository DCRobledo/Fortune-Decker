using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    private bool isGamePaused;
    private bool isBulletTimeOn;

    public static Action pauseEvent;
    public static Action unPauseEvent;

    [Header("Coroutine Service")]

    [SerializeField]
    private GameObject coroutineHandlerPrefab;

    [Header("Bullet Time")]

    [SerializeField] [Range(0.2f, 5f)]
    private float bulletTimeLimit;

    [SerializeField]
    private GameObject bulletTimeTooltipPrefab;

    private GameObject bulletTimeTooltip;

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


    public void EnterBulletTime(bool showUI = false)
    {
        // Spawn tooltip
        bulletTimeTooltip = Instantiate(bulletTimeTooltipPrefab, PlayerController.instance.GetPlayerPosition(), Quaternion.identity);

        // Show UI if needed
        if(showUI)
        {
            UIController.instance.PushPage(UIType.BULLET_TIME);
        }

        // Slow Down Game
        Time.timeScale = 0.25f;

        // Start Timer
        StartCoroutine(BulletTimeTimer());

        // Invoke event
        enterBulletTimeEvent?.Invoke();

        isBulletTimeOn = true;
    }

    public void ExitBulletTime()
    {
        if(isBulletTimeOn)
        {
            //Destroy bullet time tooltip
            Destroy(bulletTimeTooltip);

            // Hide UI if needed
            if(UIController.instance.IsPageOnTopOfStack(UIType.BULLET_TIME))
            {
                UIController.instance.PopPage();
            }

            // Return to normal game pace
            Time.timeScale = 1f;

            // Invoke event
            exitBulletTimeEvent?.Invoke();

            isBulletTimeOn = false;
        }
        
    }

    private IEnumerator BulletTimeTimer()
    {
        // We divide the time limit by 4 because we have already slowed down the game loop by 4
        yield return new WaitForSeconds(bulletTimeLimit / 4f);

        ExitBulletTime();
    }


    public void ExitGame()
    {
        Application.Quit();
    }


    public Vector3 GetTooltipPosition()
    {
        if(bulletTimeTooltip != null)
        {
            return bulletTimeTooltip.transform.position;
        }

        return Vector3.zero;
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
