using System;

public interface ICard
{
    public void Execute();

    public void Init();

    public bool IsExhausted();

    public void Discard();

    public CardSO GetData();
}