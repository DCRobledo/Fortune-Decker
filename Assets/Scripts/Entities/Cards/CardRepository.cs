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


    public CardSO GetCard(int target = -1)
    {
        return target >= 0 ? availableCards[target] : availableCards[UnityEngine.Random.Range(0, availableCards.Count)];
    }
}