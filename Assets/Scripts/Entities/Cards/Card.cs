using System;
using UnityEngine;


[System.Serializable]
public abstract class Card : ICard
{
    protected CardSO dataSO;

    protected int usagesCount;

    public Action cardDiscartedEvent;


    public virtual void Execute()
    {
        this.usagesCount--;
    }

    public virtual void Init()
    {
        cardDiscartedEvent += CardController.instance.DiscardActiveCard;

        this.usagesCount = GetData().maxUsages;
    }
    

    public void Discard()
    {
        cardDiscartedEvent?.Invoke();
    }

    public void Reset() 
    {
        this.usagesCount = GetData().maxUsages;
    }


    public bool IsExhausted()
    {
        return this.usagesCount <= 0;
    }

    public CardSO GetData()
    {
        return this.dataSO;
    }

    public int GetUsagesCount()
    {
        return this.usagesCount;
    }
}