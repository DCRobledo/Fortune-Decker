using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class LevelUpUI : MonoBehaviour
{
    [SerializeField]
    private GameObject options;

    [SerializeField]
    private GameObject optionSelector;

    [SerializeField]
    private GameObject selectedOptionBorder;

    [SerializeField]
    private GameObject buttonOverlay;

    [SerializeField]
    private TextMeshProUGUI cardDescription;

    [SerializeField] [Range(1, 10)]
    private int numOfOptions = 3;

    private List<CardSO> optionsSOs;

    private int selectedOption;


    private void OnEnable() 
    {
        ShowOptions();
    }

    private void OnDisable() 
    {
        buttonOverlay.SetActive(true);

        selectedOptionBorder.SetActive(false);

        cardDescription.text = "";
    }

    private void ShowOptions()
    {
        // Clear last options
        ClearOptions();

        // Select three unique cards from the repository
        optionsSOs = CardRepository.instance.GetCards(numOfOptions);

        foreach(CardSO cardSO in optionsSOs)
        {
            if(cardSO != null)
            {
                // Instantiate the gameobjects
                GameObject cardOption = GameObject.Instantiate(CardController.instance.GetCardPrefab(), options.transform);

                // Import visual properties
                cardOption.GetComponent<CardGO>().ImportProperties(cardSO);

                // Bind events
                BindEvents(cardOption);
            }
        }
    }

    private void ClearOptions()
    {
        foreach (Transform child in options.transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void BindEvents(GameObject cardOption)
    {
        // Add the EventTrigger component
        EventTrigger trigger = cardOption.AddComponent<EventTrigger>();

        // Create a new entry for PointerClick -> SelectOption
        EventTrigger.Entry pointerClickEntry = new EventTrigger.Entry();

        pointerClickEntry.eventID = EventTriggerType.PointerClick;

        pointerClickEntry.callback.AddListener((eventData) => 
        {
            SelectOption(cardOption.transform.GetSiblingIndex());
        });

        trigger.triggers.Add(pointerClickEntry);


        // Create a new entry for PointerEnter -> MoveSelector & ChangeCardDescription
        EventTrigger.Entry pointerEnterEntry = new EventTrigger.Entry();

        pointerEnterEntry.eventID = EventTriggerType.PointerEnter;

        pointerEnterEntry.callback.AddListener((eventData) => 
        {
            MoveSelector(cardOption.transform.position.x);
        });

        pointerEnterEntry.callback.AddListener((eventData) => 
        {
            ChangeCardDescription(optionsSOs[cardOption.transform.GetSiblingIndex()].description);
        });

        trigger.triggers.Add(pointerEnterEntry);
    }

    private void SelectOption(int optionIndex) 
    {
        // Set index for confirm
        selectedOption = optionIndex;

        // Show border
        selectedOptionBorder.SetActive(true);

        selectedOptionBorder.GetComponent<RectTransform>().position = options.transform.GetChild(optionIndex).GetComponent<RectTransform>().position;

        // Allow confirmation
        buttonOverlay.SetActive(false);
    }

    private void MoveSelector(float x) 
    {
        Vector3 selectorPosition = optionSelector.GetComponent<RectTransform>().position;

        optionSelector.GetComponent<RectTransform>().position = new Vector3(x, selectorPosition.y, selectorPosition.z);
    }

    private void ChangeCardDescription(string cardDescription)
    {
        this.cardDescription.text = cardDescription;
    }

    public void ConfirmOption()
    {
        CardController.instance.AddCardToDeck(optionsSOs[selectedOption]);
    }
}
