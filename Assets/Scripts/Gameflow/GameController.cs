using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    private IGameFlowService gameFlowService;

    [Header("Start Sequence")]

    [SerializeField]
    private bool playStartSequence = true;

    [SerializeField]
    private GameObject startCollider;

    [SerializeField]
    private GameObject startCard;

    [SerializeField]
    private GameObject retryCard;

    [SerializeField]
    private GameObject exitCard;

    [Header("Bullet Time")]

    [SerializeField]
    private GameObject bulletTimeTooltipPrefab;


    private void Awake() 
    {
        instance = this;

        ServiceLocator.instance.SetService<ICoroutineService>(new CoroutineHandler());

        ServiceLocator.instance.SetService<IPauseService>(new PauseHandler());

        ServiceLocator.instance.SetService<IGameFlowService>(new GameFlowHandler());

        ServiceLocator.instance.SetService<IBulletTimeService>(new BulletTimeSwitcher());

        ServiceLocator.instance.SetService<IInstantiationService>(new InstantiationHandler());

        ServiceLocator.instance.SetService<IParticlesService>(new ParticlesHandler());
    }

    private void Start() 
    {
        this.gameFlowService = ServiceLocator.instance.GetService<IGameFlowService>();

         if(playStartSequence)
        {
            PlayStartSequence();
        }

        else
        {
            gameFlowService.OnStartGame(true);
        }
    }

    private void OnEnable() 
    {
        PlayerController.playerDeathEvent += GameOver;
    }

    private void OnDisable() 
    {
        PlayerController.playerDeathEvent -= GameOver;
    }

    private void Update() 
    {
        // [drobledo]: PLACEHOLDER -> Force Game Over
        if(Input.GetKeyDown(KeyCode.E))
        {
            PlayEndSequence(true);
        }
    }


    public void StartGame()
    {
        gameFlowService.OnStartGame();
    }

    public void PlayStartSequence()
    {
        gameFlowService.OnStartSequence();
    }

    public void GameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        // Stop game
        ServiceLocator.instance.GetService<IGameFlowService>().SetIsGameStarted(false);

        // Fade out music
        ServiceLocator.instance.GetService<IAudioService>().FadeOutSound("regular_music", 1f);

        // Stop both player and enemies movement
        ServiceLocator.instance.GetService<IInputService>().OnDisableInput();
        EnemyController.instance.StopAllEnemies();

        // Play player hit SFX
        ServiceLocator.instance.GetService<IAudioService>().PlaySound("player_hit");

        yield return new WaitForSeconds(2f);

        // Make player look down
        PlayerController.instance.GetPlayerComponent<PlayerGraphics>().SetMovingAnimation(new Vector2(0, -1f));

        // Play HUD game over animation and SFX
        HUD.instance.GetComponent<Animator>().enabled = true;
        ServiceLocator.instance.GetService<IAudioService>().PlaySound("heart_beat");

        float animationDuration = HUD.instance.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.length;
        yield return new WaitForSeconds(animationDuration);

        // Play player game over animation and SFX
        PlayerController.instance.GetPlayerComponent<Animator>().SetTrigger("gameOver");
        ServiceLocator.instance.GetService<IAudioService>().PlaySound("vanish");

        animationDuration = PlayerController.instance.GetPlayerComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.length;
        yield return new WaitForSeconds(animationDuration);

        // End game
        gameFlowService.OnEndSequence(false);
    }

    public void EndGame()
    {
        gameFlowService.OnEndGame();
    }

    public void PlayEndSequence(bool isWin)
    {
        gameFlowService.OnEndSequence(isWin);
    }

    
    public void Retry()
    {
        gameFlowService.OnRetry();
    }

    public void ExitGame()
    {
        gameFlowService.OnExitGame();
    }

    public void PlayRetryAndExitSequence(bool isExit)
    {
        gameFlowService.OnRetryAndExitSequence(isExit);
    }


    public GameObject GetBulletTimeTooltipPrefab()
    {
        return this.bulletTimeTooltipPrefab;
    }


    public void SetStartCardActive(bool isActive)
    {
        startCard.SetActive(isActive);
    }

    public void SetRetryCardActive(bool isActive)
    {
        retryCard.SetActive(isActive);
    }

    public void SetExitCardActive(bool isActive)
    {
        exitCard.SetActive(isActive);
    }

    public void SetStartColliderActive(bool isActive)
    {
        startCollider.SetActive(isActive);
    }
}