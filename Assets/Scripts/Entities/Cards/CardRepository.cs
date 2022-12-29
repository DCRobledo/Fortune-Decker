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

    public List<CardSO> GetCards(int amount)
    {
        List<CardSO> cardSOs = new List<CardSO>();

        bool[] selectorChecker = new bool[availableCards.Count];

        for(int i = 0; i < amount; i++)
        {
            int selector = 0;

            int loopProtector = 0;

            do
            {
                selector = UnityEngine.Random.Range(0, availableCards.Count);

                // Prevent game from freezing
                loopProtector++;

                if(loopProtector > 1000)
                {
                    Debug.LogWarning($"[WARNING]: You are trying to show {amount} cards but there are only {availableCards.Count} available");

                    return cardSOs;
                }
            } 
            while (selectorChecker[selector]);

            cardSOs.Add(availableCards[selector]);

            selectorChecker[selector] = true;
        }

        return cardSOs;
    }
}