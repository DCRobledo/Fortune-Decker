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


    public void EndGame()
    {
        gameFlowService.OnEndGame();
    }

    public void PlayEndSequence(bool isWin)
    {
        gameFlowService.OnEndSequence(isWin, CardController.instance.GetNumOfCards());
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