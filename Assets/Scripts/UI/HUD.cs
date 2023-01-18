using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class HUD : MonoBehaviour
{
    public static HUD instance;

    [Header("References")]

    [SerializeField]
    private Image experienceBar;

    private float experienceBarMaxHeight;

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
        UpdateLifes(PlayerController.instance.GetLifes());
    }

    private void OnEnable() 
    {
        CardController.cardAddedEvent += delegate { UpdateNumOfCards(); };

        PlayerController.lifesModifiedEvent += UpdateLifes;
    }

    private void OnDisable() 
    {
        CardController.cardAddedEvent -= delegate { UpdateNumOfCards(); };

        PlayerController.lifesModifiedEvent -= UpdateLifes;
    }


    public void UpdateLifes(int currentLifes) 
    {
        foreach (Transform life in lifes.GetComponentInChildren<Transform>())
        {
            life.gameObject.GetComponent<Image>().enabled = true;
        }

        for (int i = lifes.childCount - 1; i >= currentLifes; i--)
        {
            lifes.GetChild(i).gameObject.GetComponent<Image>().enabled = false;
        }
    }

    public void UpdateNumOfCards() 
    {
        numOfCards.text = $"{CardController.instance.GetNumOfCards()}";
    }

    public void UpdateExperienceBar() 
    {
        RectTransform rectTransform = experienceBar.transform as RectTransform;

        float newHeight = experienceBarMaxHeight * PlayerController.instance.GetExperienceProgress();

        rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, newHeight);
    }
}
