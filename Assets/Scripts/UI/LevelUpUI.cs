using System;
using System.Collections.Generic;

using TMPro;

using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class LevelUpUI : MonoBehaviour
{
    public static LevelUpUI instance;

    [Header("References")]

    [SerializeField]
    private GameObject options;

    [SerializeField]
    private GameObject optionSelector;

    [SerializeField]
    private GameObject selectedOptionBorder;

    [SerializeField]
    private GameObject confirmButtonOverlay;

    [SerializeField]
    private GameObject chooseAnotherCardButtonOverlay;

    [SerializeField]
    private TextMeshProUGUI chooseAnotherCardButtonText;

    [SerializeField]
    private TextMeshProUGUI cardDescription;

    [SerializeField]
    private GameObject packIndicators;

    private int packSize = 1;

    [Header("Options Settings")]

    [SerializeField] [Range(1, 10)]
    private int numOfOptions = 3;

    private List<CardSO> optionsSOs;

    private int selectedOption;

    private IPauseService pauseService;
    private IInputService inputService;
    private IDeviceService deviceService;
    private IAudioService audioService;

    public static Action<CardSO> confirmEvent;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        inputService = ServiceLocator.instance.GetService<IInputService>();
        pauseService = ServiceLocator.instance.GetService<IPauseService>();
        deviceService = ServiceLocator.instance.GetService<IDeviceService>();
        audioService = ServiceLocator.instance.GetService<IAudioService>();
    }

    private void OnEnable() 
    {
        if(pauseService == null || inputService == null || deviceService == null)
        {
            Start();
        }

        // Activate gamepad input for UI
        inputService.ToggleUIInput(true);

        pauseService.Pause();

        Init();
    }

    private void OnDisable() 
    {
        // Deactivate gamepad input for UI
        inputService.ToggleUIInput(false);
    }


    private void Init()
    {
        // Hide or Show UI elements
        optionSelector.SetActive(false);

        selectedOptionBorder.SetActive(false);

        confirmButtonOverlay.SetActive(true);

        chooseAnotherCardButtonOverlay.SetActive(true);

        UpdateChooseAnotherCardButton();
        
        cardDescription.text = "";

        // Set card packs
        int playerLevel = PlayerController.instance.GetPlayerLevel();

        if(playerLevel >= 10)
        {   
            if(playerLevel < 15)
            {
                packSize = 2;
            }

            else if(playerLevel < 25)
            {
                packSize = 3;
            }

            else 
            {
                packSize = 10;
            }

            SetCardPacks();
        }

        else
        {
            packIndicators.SetActive(false);
        }

        // Show card options
        ShowOptions();

        // Select default option if gamepad is on
        if (deviceService.IsGamepad())
        {
            SelectOption(Mathf.RoundToInt(options.transform.childCount / 4));
        }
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

        // Show border and tooltip
        selectedOptionBorder.SetActive(true);

        selectedOptionBorder.GetComponent<RectTransform>().position = options.transform.GetChild(optionIndex).GetComponent<RectTransform>().position;

        optionSelector.SetActive(true);

        // Change card description
        ChangeCardDescription(optionIndex);

        // Allow confirmation
        if(!deviceService.IsGamepad())
        {
            confirmButtonOverlay.SetActive(false);

            if(HUD.instance.GetNumOfCardsToChoose() > 1)
            {
                chooseAnotherCardButtonOverlay.SetActive(false);
            }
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

        audioService.PlaySound("hover_UI");
    }

    private void ChangeCardDescription(int optionIndex)
    {
        this.cardDescription.text = optionsSOs[optionIndex].description;
    }


    public void ConfirmOption()
    {
        if(!confirmButtonOverlay.activeInHierarchy)
        {
            for(int i = 0; i < packSize; i++)
            {
                confirmEvent?.Invoke(optionsSOs[selectedOption]);
            }

            HUD.instance.UpdateLevelUpIndicator(-1);
        
            UIController.instance.PopPage();

            audioService.PlaySound("select_UI");

            pauseService.UnPause();
        }
    }

    public void ChooseAnotherCard()
    {
        if(!chooseAnotherCardButtonOverlay.activeInHierarchy)
        {
            for(int i = 0; i < packSize; i++)
            {
                confirmEvent?.Invoke(optionsSOs[selectedOption]);
            }

            HUD.instance.UpdateLevelUpIndicator(-1);

            audioService.PlaySound("select_UI");
        
            Init();
        }
    }

    public void ConfirmSelectedButton()
    {
        if(IsGamepadOnConfirmButton())
        {
            ConfirmOption();
        }

        else
        {
            ChooseAnotherCard();
        }
    }

    private void UpdateChooseAnotherCardButton()
    {
        int numOfCardsToChoose = HUD.instance.GetNumOfCardsToChoose() - 1;

        chooseAnotherCardButtonText.text = $"ADD ANOTHER CARD ({numOfCardsToChoose.ToString()})";
    }


    public void SetCardPacks()
    {
        packIndicators.SetActive(true);

        foreach(TextMeshProUGUI sizeText in packIndicators.GetComponentsInChildren<TextMeshProUGUI>())
        {
            sizeText.text = packSize.ToString();
        }
    }


    public void NavigateOptions(Vector2 navigationDirection)
    {   
        // Navigate between options
        if(IsGamePadOnCards() && navigationDirection.x != 0)
        {
            int newSelectedOption = selectedOption + (int) navigationDirection.x;

            if(newSelectedOption >= 0 && newSelectedOption < numOfOptions)
            {
                SelectOption(newSelectedOption);
                MoveSelector(newSelectedOption);
                ChangeCardDescription(newSelectedOption);
            }
        }

        // Navigate to and from buttons
        else if(navigationDirection.y != 0)
        {
            // We are in the confirm button
            if(IsGamepadOnConfirmButton())
            {
                if(navigationDirection.y > 0)
                {
                    SetIsGamepadOnConfirmButton(false);
                    SetIsGamepadOnChooseAnotherCardButton(false);
                }
            }

            // We are not in the confirm button
            else
            {
                if(navigationDirection.y < 0)
                {
                    SetIsGamepadOnConfirmButton(true);
                }
            }
        }

        // Navigate between buttons
        else if(!IsGamePadOnCards() && navigationDirection.x != 0)
        {
            if(IsGamepadOnConfirmButton())
            {
                SetIsGamepadOnConfirmButton(false);
                SetIsGamepadOnChooseAnotherCardButton(true);
            }

            else
            {
                SetIsGamepadOnConfirmButton(true);
                SetIsGamepadOnChooseAnotherCardButton(false);
            }
        }
    }


    private bool IsGamePadOnCards()
    {
        return !(IsGamepadOnConfirmButton() || IsGamepadOnChooseAnotherCardButton());
    }

    private void SetIsGamepadOnConfirmButton(bool value)
    {
        confirmButtonOverlay.SetActive(!value);
    }

    private bool IsGamepadOnConfirmButton()
    {
        return !confirmButtonOverlay.activeInHierarchy;
    }

    private void SetIsGamepadOnChooseAnotherCardButton(bool value)
    {
        chooseAnotherCardButtonOverlay.SetActive(!value);
    }

    private bool IsGamepadOnChooseAnotherCardButton()
    {
        return !chooseAnotherCardButtonOverlay.activeInHierarchy;
    }
}
