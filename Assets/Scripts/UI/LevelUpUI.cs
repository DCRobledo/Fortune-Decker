using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class LevelUpUI : MonoBehaviour
{
    public static LevelUpUI instance;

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


    private void Awake() 
    {
        instance = this;
    }

    private void OnEnable() 
    {
        // Pause game
        GameController.instance.Pause();

        // Activate gamepad input for UI
        PlayerController.instance.ToggleUIInput(true);

        // Hide or Show UI elements
        optionSelector.SetActive(false);

        selectedOptionBorder.SetActive(false);

        buttonOverlay.SetActive(true);
        
        cardDescription.text = "";

        // Show card options
        ShowOptions();

        // Select default option if gamepad is on
        if (PlayerController.instance.isGamepad)
        {
            SelectOption(Mathf.RoundToInt(options.transform.childCount / 2));
        }
    }

    private void OnDisable() 
    {
        // Unpause game
        GameController.instance.UnPause();

        // Deactivate gamepad input for UI
        PlayerController.instance.ToggleUIInput(false);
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
            MoveSelector(cardOption.transform.GetSiblingIndex());
        });

        pointerEnterEntry.callback.AddListener((eventData) => 
        {
            ChangeCardDescription(cardOption.transform.GetSiblingIndex());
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
        if(!PlayerController.instance.isGamepad)
        {
            buttonOverlay.SetActive(false);
        }
    }

    private void MoveSelector(int optionIndex) 
    {
        if(!optionSelector.activeInHierarchy)
        {
            optionSelector.SetActive(true);
        }

        Vector3 selectorPosition = optionSelector.GetComponent<RectTransform>().position;

        optionSelector.GetComponent<RectTransform>().position = new Vector3
        (
            options.transform.GetChild(optionIndex).position.x,
            selectorPosition.y,
            selectorPosition.z
        );
    }

    private void ChangeCardDescription(int optionIndex)
    {
        this.cardDescription.text = optionsSOs[optionIndex].description;
    }


    public void ConfirmOption()
    {
        if(!buttonOverlay.activeInHierarchy)
        {
            CardController.instance.AddCardToDeck(optionsSOs[selectedOption]);

            this.gameObject.SetActive(false);
        }
    }


    public void NavigateOptions(Vector2 navigationDirection)
    {   
        // Navigate between options
        if(!IsGamepadOnConfirmButton() && navigationDirection.x != 0)
        {
            int newSelectedOption = selectedOption + (int) navigationDirection.x;

            if(newSelectedOption >= 0 && newSelectedOption < numOfOptions)
            {
                SelectOption(newSelectedOption);
                MoveSelector(newSelectedOption);
                ChangeCardDescription(newSelectedOption);
            }
        }

        // Navigate to and from confirm button
        else 
        {
            // We are in the confirm button
            if(IsGamepadOnConfirmButton())
            {
                if(navigationDirection.y > 0)
                {
                    SetIsGamepadOnConfirmButton(false);
                }
            }

            // We are not in the confirm buttn
            else
            {
                if(navigationDirection.y < 0)
                {
                    SetIsGamepadOnConfirmButton(true);
                }
            }
        }
    }

    private void SetIsGamepadOnConfirmButton(bool value)
    {
        buttonOverlay.SetActive(!value);
    }

    private bool IsGamepadOnConfirmButton()
    {
        return !buttonOverlay.activeInHierarchy;
    }
}
