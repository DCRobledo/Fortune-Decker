using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardController : MonoBehaviour
{
    public static CardController instance;

    private GameObject hand;

    [SerializeField]
    private List<ICard> deck = new List<ICard>();

    [SerializeField]
    private List<ICard> discards = new List<ICard>();

    [SerializeField]
    private GameObject cardPrefab;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        this.hand = GameObject.Find("hand");

        // Add starting card
        AddCardToDeck(0);

        // PLACEHOLDER
        AddCardToDeck();
        AddCardToDeck();

        ShuffleDeck();
    }

    private void InitializeDeck()
    {
        foreach(ICard card in deck)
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
            ICard tmp = deck[i];

            int randomIndex = UnityEngine.Random.Range(i, deck.Count);

            deck[i] = deck[randomIndex];

            deck[randomIndex] = tmp;
        }

        // Refill hand
        ReFillHand();
    }

    private void AddCardToDeck(int target = -1)
    {
        // Get the card data
        CardSO cardSO = CardRepository.instance.GetCard(target);

        if (cardSO != null)
        {
            // Instantiate the corresponding sub-class
            ICard newCard = null;

            switch (cardSO.cardType)
            {
                case CardType.SHOOT:   newCard = new ShootCard(cardSO);   break;
                case CardType.AOE:     newCard = new AOECard(cardSO);     break;
                case CardType.EFFECT:  newCard = new EffectCard(cardSO);  break;
                case CardType.SPECIAL: newCard = new SpecialCard(cardSO); break;
                case CardType.FINAL:   newCard = new FinalCard(cardSO);   break;
            }

            // Add it to the deck
            deck.Add(newCard);
        }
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
            handCard.GetComponent<CardGO>().ImportProperties(deck[i].GetData());

            // Set its transform
            handCard.transform.SetAsFirstSibling();

            handCard.transform.localRotation = Quaternion.Euler(0, 0, i * 5);
        }
    }

    public void DiscardActiveCard() 
    {   
        // Reset card usages
        deck[0].Reset();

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

    public ICard GetActiveCard()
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
