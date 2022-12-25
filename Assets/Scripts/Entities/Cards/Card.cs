using System;
using UnityEngine;


[System.Serializable]
public abstract class Card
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
    

    public virtual void Discard()
    {
        cardDiscartedEvent?.Invoke();
    }

    public virtual void Reset() 
    {
        this.usagesCount = GetData().maxUsages;
    }


    public virtual bool IsExhausted()
    {
        return this.usagesCount <= 0;
    }

    public virtual CardSO GetData()
    {
        return this.dataSO;
    }

    public virtual int GetUsagesCount()
    {
        return this.usagesCount;
    }
}