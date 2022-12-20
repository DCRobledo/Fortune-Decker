using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardController : MonoBehaviour
{
    public static CardController instance;

    private GameObject hand;

    [SerializeField]
    private List<Card> deck;

    [SerializeField]
    private List<Card> discards;

    [SerializeField]
    private GameObject cardPrefab;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        this.hand = GameObject.Find("hand");

        InitializeDeck();

        ShuffleDeck();
    }

    private void InitializeDeck()
    {
        foreach(Card card in deck)
        {
            card.Init();
        }
    }

    private void ShuffleDeck()
    {
        // Make sure no cards are on the hand
        ClearHand();

        // Move discards into deck
        ClearDiscards();

        // Shuffle the deck
        for (int i = 0; i < deck.Count; i++)
        {
            Card tmp = deck[i];

            int randomIndex = UnityEngine.Random.Range(i, deck.Count);

            deck[i] = deck[randomIndex];

            deck[randomIndex] = tmp;
        }

        // Refill hand
        ReFillHand();
    }

    private void ClearDiscards()
    {
        deck.AddRange(discards);
        discards.Clear();
    }

    private void ClearHand()
    {
        foreach (Transform child in hand.transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void ReFillHand()
    {
        ClearHand();

        for (int i = 0; i < deck.Count && i < 3; i++) 
        {
            // Instantiate CardGO
            GameObject handCard = GameObject.Instantiate(cardPrefab, parent:hand.transform);

            // Import its properties
            handCard.GetComponent<CardGO>().ImportProperties(deck[i]);

            // Set its transform
            handCard.transform.SetAsFirstSibling();

            handCard.transform.localRotation = Quaternion.Euler(0, 0, i * 5);
        }
    }

    public void DiscardActiveCard() 
    {   
        // Add card to discards
        discards.Add(deck[0]);

        // Remove card from deck
        deck.RemoveAt(0);

        // Remove card from hand
        Destroy(hand.transform.GetChild(0).gameObject);

        // Refill hand
        ReFillHand();

        // Shuffle deck if needed
        if(IsDeckEmpty())
            ShuffleDeck();
    }

    public Card GetActiveCard()
    {
        return deck[0];
    }

    public int GetNumOfCards() 
    {
        return deck.Count + discards.Count;
    }

    private bool IsDeckEmpty()
    {
        return deck.Count <= 0;
    }
}
