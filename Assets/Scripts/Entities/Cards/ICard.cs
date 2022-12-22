public interface ICard
{
    public void Execute();

    public void Init();

    public void Discard();

    public void Reset();

    public bool IsExhausted();

    public CardSO GetData();

    public int GetUsagesCount();
}