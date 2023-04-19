using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

[DisallowMultipleComponent]
public class CardController : MonoBehaviour
{
    public static CardController instance;

    [SerializeField]
    private GameObject hand;

    [SerializeField] [Range(1, 5)]
    private int handSize = 3;

    [SerializeField] [Range(1, 35)]
    private int numOfStartingCards = 1;

    private List<Card> deck = new List<Card>();

    private List<Card> discards = new List<Card>();

    [SerializeField]
    private GameObject cardPrefab;
    
    public static Action<Card> cardAddedEvent;
    public static Action<Card> cardDiscartedEvent;
    public static Action<Card> activeCardSwitchedEvent;

    private IAudioService audioService;

    private bool isOnDiscardAnimation = false;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        // Add starting cards
        for(int i = 0; i < numOfStartingCards ; ++i)
        {
            AddCardToDeck(i);
        }

        ShuffleDeck();

        audioService = ServiceLocator.instance.GetService<IAudioService>();
    }

    private void OnEnable() 
    {
        PlayerSkills.cardUsedEvent += UpdateActiveCardChargesText;

        LevelUpUI.confirmEvent += AddCardToDeck;
    }

    private void OnDisable() 
    {
        PlayerSkills.cardUsedEvent -= UpdateActiveCardChargesText;

        LevelUpUI.confirmEvent -= AddCardToDeck;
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

        if(audioService != null)
        {
            audioService.PlaySound("hand_refill");
        }

        // Refill hand
        ReFillHand();

        hand.GetComponent<Animator>().SetTrigger("reFill");
    }


    private void AddCardToDeck(int target = -1)
    {
        // Get the card data
        CardSO cardSO = CardRepository.instance.GetCard(target);

        if (cardSO != null)
        {
            // Add the new card to the deck
            Card newCard = CreateCard(cardSO);

            deck.Add(newCard);

            cardAddedEvent?.Invoke(newCard);
        }
    }

    private void AddCardToDeck(CardSO cardSO)
    {
        if (cardSO != null)
        {
            // Add the new card on top of the deck
            Card newCard = CreateCard(cardSO);

            deck.Insert(1, newCard);

            cardAddedEvent?.Invoke(newCard);

            // Discard active card
            DiscardActiveCard(false, true);
        }
    }

    public Card CreateCard(CardSO cardSO)
    {
        // Instantiate the corresponding sub-class
        Card newCard = null;

        switch (cardSO.cardType)
        {
            case CardType.SHOOT:   newCard = new ShootCard(cardSO);   break;
            case CardType.AOE:     newCard = new AOECard(cardSO);     break;
            case CardType.EFFECT:  newCard = new EffectCard(cardSO);  break;
            case CardType.DASH:    newCard = new DashCard(cardSO);  break;
            case CardType.FINAL:   newCard = new FinalCard(cardSO);   break;
        }

        newCard.discardEvent += delegate { DiscardActiveCard(); };

        return newCard;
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

        for (int i = 0; i < deck.Count && i < handSize; i++) 
        {
            // Instantiate CardGO
            GameObject handCard = GameObject.Instantiate(cardPrefab, hand.transform);

            // Import its properties
            handCard.GetComponent<CardGO>().ImportProperties(deck[i].GetData());

            UpdateActiveCardChargesText(deck[i]);

            // Set its transform
            handCard.transform.SetAsFirstSibling();

            handCard.transform.localRotation = Quaternion.Euler(0, 0, i * 5);
        }
    }



    private void DiscardActiveCard(bool invokeEvent = true, bool instantChange = false) 
    {   
        if(!instantChange)
        {
            StartCoroutine(DiscardActiveCardCoroutine(invokeEvent));
        }
        
        else
        {
            // Add card to discards if it is not one-shoot
            if(!deck[0].IsExhausted() || !deck[0].GetData().destroyOnDiscard)
            {
                discards.Add(deck[0]);
            }

            // Reset card usages
            deck[0].Reset();

            // Remove card from deck
            deck.RemoveAt(0);

            // Remove card from hand
            Destroy(hand.transform.GetChild(0).gameObject);

            // Shuffle deck if needed
            if(IsDeckEmpty())
            {
                ShuffleDeck();
            }

            // Refill hand
            ReFillHand();
            
            activeCardSwitchedEvent?.Invoke(GetActiveCard());
        }
    }

    private IEnumerator DiscardActiveCardCoroutine(bool invokeEvent = true)
    {
        isOnDiscardAnimation = true;

        float animationDuration = GetActiveCardGO().GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.length;

        audioService.PlaySound("hand_next_card");

        yield return new WaitForSeconds(animationDuration - 0.2f);

        isOnDiscardAnimation = false;

        if(invokeEvent)
        {
            cardDiscartedEvent?.Invoke(deck[0]);
        }
        
        AfterDiscardActiveCard();
    }

    private void AfterDiscardActiveCard()
    {
        // Add card to discards if it is not one-shoot
        if(!deck[0].IsExhausted() || !deck[0].GetData().destroyOnDiscard)
        {
            discards.Add(deck[0]);
        }

        // Reset card usages
        deck[0].Reset();

        // Remove card from deck
        deck.RemoveAt(0);

        // Remove card from hand
        Destroy(hand.transform.GetChild(0).gameObject);

        // Shuffle deck if needed
        if(IsDeckEmpty())
        {
            ShuffleDeck();
        }

        // Refill hand
        ReFillHand();
        
        activeCardSwitchedEvent?.Invoke(GetActiveCard());
    }

    public void ChangeActiveCard(bool forward)
    {
        if(hand.transform.childCount > 1)
        {
            if(hand.transform.childCount > 2)
            {
                if(forward)
                {
                    // Move first card to last
                    SwitchCardIndex(0, 2);

                    // Move middle card to first
                    SwitchCardIndex(1, 0);

                } 
                else
                {
                    // Move last card to first
                    SwitchCardIndex(2, 0);

                    // Move middle card to last
                    SwitchCardIndex(1, 2);
                }
            }

            else
            {
                // Switch first and second
                SwitchCardIndex(0, 1);
            }

            if(audioService != null)
            {
                audioService.PlaySound("hand_switch");
            }

            ReFillHand();

            GetHandCard(0).GetComponent<Animator>().SetTrigger("right");
            GetHandCard(1).GetComponent<Animator>().SetTrigger("left");
            
            activeCardSwitchedEvent?.Invoke(GetActiveCard());
        }
        
    }

    private void SwitchCardIndex(int oldIndex, int newIndex)
    {
        Card tmp = deck[oldIndex];

        deck[oldIndex] = deck[newIndex];

        deck[newIndex] = tmp;
    
    }

    private void UpdateActiveCardChargesText(Card card)
    {
        GetActiveCardGO().UpdateChargesText(card.GetUsagesCount(), card.GetData().maxUsages);
    }


    public Card GetActiveCard()
    {
        return deck[0];
    }

    public CardGO GetActiveCardGO()
    {
        return hand.transform.GetChild(hand.transform.childCount - 1).GetComponent<CardGO>();
    }

    public GameObject GetHandCard(int index)
    {
        CardGO[] handChildren = hand.transform.GetComponentsInChildren<CardGO>();

        return handChildren[index].gameObject;
    }

    public int GetNumOfCards() 
    {
        return deck.Count + discards.Count;
    }

    private bool IsDeckEmpty()
    {
        return deck.Count <= 0;
    }

    public GameObject GetCardPrefab()
    {
        return this.cardPrefab;
    }

    public bool IsOnDiscardAnimation()
    {
        return this.isOnDiscardAnimation;
    }
}