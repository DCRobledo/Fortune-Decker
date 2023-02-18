using System;
using UnityEngine;


[System.Serializable]
public abstract class Card
{
    protected CardSO dataSO;

    protected int usagesCount;


    public virtual void Execute()
    {
        this.usagesCount--;
    }


    public virtual void Init()
    {
        this.usagesCount = GetData().maxUsages;
    }

    public virtual void Discard()
    {
        CardController.instance.DiscardActiveCard();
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