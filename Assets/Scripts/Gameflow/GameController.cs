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
            gameFlowService.OnStartSequence();
        }

        else
        {
            gameFlowService.OnStartGame(true);
        }
    }


    public void StartGame(bool playStartSequence)
    {
        gameFlowService.OnStartGame();
    }

    public void ExitGame()
    {
        gameFlowService.OnExitGame();
    }


    public GameObject GetBulletTimeTooltipPrefab()
    {
        return this.bulletTimeTooltipPrefab;
    }


    public void SetStartCardActive(bool isActive)
    {
        startCard.SetActive(isActive);
    }

    public void SetStartColliderActive(bool isActive)
    {
        startCollider.SetActive(isActive);
    }
}