using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    private bool isBulletTimeOn;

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

    public CoroutineHandler CreateCoroutineHandler(IEnumerator coroutine, float duration)
    {
        GameObject coroutineHandler = GameObject.Instantiate(coroutineHandlerPrefab, this.transform);

        CoroutineHandler coroutineComponent = coroutineHandler.GetComponent<CoroutineHandler>();

        coroutineComponent.RunCoroutine(coroutine, duration);

        return coroutineComponent;
    }
}
