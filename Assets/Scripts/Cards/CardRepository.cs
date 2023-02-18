using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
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
        // When selecting cards, we need to make sure three condition are met:
        // 1. Each option must be unique
        // 2. The cards' levels controls if a card can appear in relation to the player's level
        // 3. The cards' rarity controls how often a card appears
        
        List<CardSO> cardSOs = new List<CardSO>();

        List<CardSO> filteredOptionsByLevel = FilterOptionsByLevel();

        for(int i = 0; i < amount; i++)
        {
            List<CardSO> filteredOptionsByRarity = FilterOptionsByRarity(filteredOptionsByLevel);

            bool[] selectorChecker = new bool[filteredOptionsByRarity.Count];

            int selector = 0;

            double loopProtector = 0;

            do
            {
                selector = UnityEngine.Random.Range(0, filteredOptionsByRarity.Count);

                // Prevent game from freezing
                loopProtector++;

                if(loopProtector > 1000000)
                {
                    if(amount > filteredOptionsByRarity.Count)
                    {
                        Debug.LogWarning($"[WARNING]: You are trying to show {amount} cards but there are only {filteredOptionsByRarity.Count} available");
                    }

                    else
                    {
                        Debug.LogWarning($"[WARNING]: The game couldn't decide which card to choose and froze");
                    }

                    return cardSOs;
                }
            } 
            while (selectorChecker[selector]);

            cardSOs.Add(filteredOptionsByRarity[selector]);

            selectorChecker[selector] = true;
        }

        return cardSOs;
    }

    private List<CardSO> FilterOptionsByLevel()
    {
        List<CardSO> filteredOptions = new List<CardSO>();

        foreach(CardSO option in availableCards)
        {
            if(CanCardAppearBasedOnLevel(option.level))
            {
                filteredOptions.Add(option);
            }
        }

        return filteredOptions;
    }

    private List<CardSO> FilterOptionsByRarity(List<CardSO> options)
    {
        CardRarity targetRarity = GetRandomCardRarity();

        List<CardSO> filteredOptions = new List<CardSO>();

        foreach(CardSO option in options)
        {
            if(option.rarity == targetRarity)
            {
                filteredOptions.Add(option);
            }
        }

        return filteredOptions;
    }

    private CardRarity GetRandomCardRarity()
    {
        int rnd = UnityEngine.Random.Range(0, 100) + 1;

        if(rnd <= 50)
        {
            return CardRarity.COMMON;
        }

        // PLACEHOLDER: Remove when more rare cards are added
        else
        {
            return CardRarity.INFREQUENT;
        }

        // else if (rnd <= 80)
        // {
        //     return CardRarity.INFREQUENT;
        // }

        // else
        // {
        //     return CardRarity.RARE;
        // }
    }

    private bool CanCardAppearBasedOnLevel(int cardLevel)
    {
        int playerLevel = PlayerController.instance.GetPlayerLevel();

        // If player level is below 5, then only level 1 cards can appear
        if(playerLevel < 5)
        {
            return cardLevel == 1;
        }

        // If player level is above 5 and below 10, then both level 1 and 2 cards can appear
        else if(playerLevel >= 5 && playerLevel < 10)
        {
           return cardLevel == 1 || cardLevel == 2;
        }

        // If player level is above 10 and below 15, then only level 2 cards can appear
        else if(playerLevel >= 10 && playerLevel < 15)
        {
            return cardLevel == 2;
        }
        
        // If player level is above 15 and below 20, then both level 2 and 3 cards can appear
        else if(playerLevel >= 15 && playerLevel < 20)
        {
            return cardLevel == 2 || cardLevel == 3;
        }
        
        // If player level is above 20, only level 3 cards can appear
        else 
        {
            return cardLevel == 3;
        }
    }
}