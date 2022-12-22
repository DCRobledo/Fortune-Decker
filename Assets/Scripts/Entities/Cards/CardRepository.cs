using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardRepository : MonoBehaviour
{
    public static CardRepository instance;

    [SerializeField]
    private List<CardSO> availableCards;

    private void Awake()
    {
        instance = this;
    }

    public CardSO GetFirstCard()
    {
        return availableCards[0];
    }

    public CardSO GetRandomCard()
    {
        return availableCards[UnityEngine.Random.Range(0, availableCards.Count)];
    }
}