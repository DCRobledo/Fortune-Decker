using UnityEngine;

[DisallowMultipleComponent]
public class GameController : MonoBehaviour
{
    public static GameController instance;

    private IGameFlowService gameFlowService;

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
    }

    private void Start() 
    {
        this.gameFlowService = ServiceLocator.instance.GetService<IGameFlowService>();
    }


    public void StartGame()
    {
        gameFlowService?.OnStartGame();
    }

    public void EndGame()
    {
        gameFlowService?.OnEndGame();
    }

    public void ExitGame()
    {
        gameFlowService?.OnExitGame();
    }

    public GameObject GetBulletTimeTooltipPrefab()
    {
        return this.bulletTimeTooltipPrefab;
    }
}