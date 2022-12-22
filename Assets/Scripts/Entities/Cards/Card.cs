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

        this.usagesCount = dataSO.maxUsages;
    }

    public bool IsExhausted()
    {
        return this.usagesCount <= 0;
    }

    public void Discard()
    {
        cardDiscartedEvent?.Invoke();
    }

    public void Reset() 
    {
        this.usagesCount = dataSO.maxUsages;
    }

    public CardSO GetData()
    {
        return this.dataSO;
    }

    // public String GetName()
    // {
    //     return this.name;
    // }

    // public CardType GetCardType()
    // {
    //     return this.cardType;
    // }

    // public int GetUsagesCount()
    // {
    //     return this.usagesCount;
    // }

    // public String GetDescription()
    // {
    //     return this.cardParameters.description;
    // }

    // public CardRarity GetRarity()
    // {
    //     return this.cardParameters.rarity;
    // }

    // public int GetLevel()
    // {
    //     return this.cardParameters.level;
    // }

    // public int GetDamage()
    // {
    //     return this.cardParameters.damage;
    // }

    // public int GetMaxUsages()
    // {
    //     return this.cardParameters.maxUsages;
    // }

    // public float GetCooldown()
    // {
    //     return this.cardParameters.cooldown;
    // }

    // public Sprite GetSprite()
    // {
    //     return this.cardParameters.cardSprite;
    // }
}