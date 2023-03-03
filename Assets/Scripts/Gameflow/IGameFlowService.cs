public interface IGameFlowService
{
    public void OnStartSequence();

    public void OnStartGame(bool byPassStartSequence = false);

    public void OnEndSequence();

    public void OnEndGame();

    public void OnExitGame();

    public bool IsGameStarted();
}
