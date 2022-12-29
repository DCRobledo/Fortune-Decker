using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    public static HUD instance;

    [SerializeField]
    private Image experienceBar;

    private float experienceBarMaxHeight;

    [SerializeField]
    private TextMeshProUGUI cardsUsages;

    [SerializeField]
    private TextMeshProUGUI numOfCards;

    [SerializeField]
    private Transform lifes;


    private void Awake() 
    {
        instance = this;    
    }

    private void Start() 
    {
        experienceBarMaxHeight = experienceBar.GetComponent<RectTransform>().sizeDelta.y;

        UpdateNumOfCards();
        UpdateExperienceBar();
        UpdateLifes();
    }

    private void OnEnable() 
    {
        CardController.cardAddedEvent += delegate { UpdateNumOfCards(); };
        CardController.cardAddedEvent += UpdateCardUsages;

        CardController.activeCardSwitchedEvent += UpdateCardUsages;

        PlayerActions.cardUsedEvent += UpdateCardUsages;
    }

    private void OnDisable() 
    {
        CardController.cardAddedEvent -= delegate { UpdateNumOfCards(); };
        CardController.cardAddedEvent -= UpdateCardUsages;

        CardController.activeCardSwitchedEvent -= UpdateCardUsages;

        PlayerActions.cardUsedEvent -= UpdateCardUsages;
    }


    public void UpdateLifes() 
    {
        foreach (Transform life in lifes.GetComponentInChildren<Transform>())
        {
            life.gameObject.GetComponent<Image>().enabled = true;
        }

        for (int i = lifes.childCount - 1; i >= PlayerController.instance.GetLifes(); i--)
        {
            lifes.GetChild(i).gameObject.GetComponent<Image>().enabled = false;
        }
    }

    public void UpdateNumOfCards() 
    {
        numOfCards.text = $"{CardController.instance.GetNumOfCards()}";
    }

    public void UpdateCardUsages(Card card) 
    {
        cardsUsages.text = $"{card.GetUsagesCount()}/{card.GetData().maxUsages}";
    }

    public void UpdateExperienceBar() 
    {
        RectTransform rectTransform = experienceBar.transform as RectTransform;

        float newHeight = experienceBarMaxHeight * PlayerController.instance.GetExperienceProgress();

        rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, newHeight);
    }
}
