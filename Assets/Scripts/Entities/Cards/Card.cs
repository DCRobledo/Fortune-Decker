using System;
using UnityEngine;


[System.Serializable]
public class Card
{
    [SerializeField]
    protected String name;

    protected CardType cardType;

    protected int usagesCount;

    [SerializeField]
    protected CardParameters cardParameters;

    public Action cardDiscartedEvent;


    public Card() {}

    public Card(CardParameters cardParameters)
    {
        this.cardParameters = cardParameters;
    }


    public String GetName()
    {
        return this.name;
    }

    public CardType GetCardType()
    {
        return this.cardType;
    }

    public int GetUsagesCount()
    {
        return this.usagesCount;
    }

    public String GetDescription()
    {
        return this.cardParameters.description;
    }

    public CardRarity GetRarity()
    {
        return this.cardParameters.rarity;
    }

    public int GetLevel()
    {
        return this.cardParameters.level;
    }

    public int GetDamage()
    {
        return this.cardParameters.damage;
    }

    public int GetMaxUsages()
    {
        return this.cardParameters.maxUsages;
    }

    public float GetCooldown()
    {
        return this.cardParameters.cooldown;
    }

    public Sprite GetSprite()
    {
        return this.cardParameters.cardSprite;
    }
}