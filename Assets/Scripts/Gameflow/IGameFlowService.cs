public interface IGameFlowService
{
    public void OnStartSequence();

    public void OnStartGame(bool byPassStartSequence = false);


    public void OnEndSequence(bool isWin, int numOfCards);

    public void OnEndGame();


    public void OnRetryAndExitSequence(bool isExit);

    public void OnRetry();

    public void OnExitGame();
    

    public void SetIsGameStarted(bool isGameStarted);

    public bool IsGameStarted();
}
