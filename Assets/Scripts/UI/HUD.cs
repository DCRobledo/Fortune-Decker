using TMPro;

using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class HUD : MonoBehaviour
{
    public static HUD instance;

    [Header("References")]

    [SerializeField]
    private Image experienceBar;

    [SerializeField]
    private GameObject levelUpIndicator;

    private float experienceBarMaxHeight;

    [SerializeField]
    private TextMeshProUGUI numOfCards;

    [SerializeField]
    private Transform lifes;

    private int numOfCardsToChoose;


    private void Awake() 
    {
        instance = this;    
    }

    private void Start() 
    {
        experienceBarMaxHeight = experienceBar.GetComponent<RectTransform>().sizeDelta.y;

        UpdateNumOfCards();
        UpdateExperienceBar(0f);
        UpdateLifes(PlayerController.instance.GetLifes());
        UpdateLevelUpIndicator(0);
    }

    private void OnEnable() 
    {
        CardController.cardAddedEvent += delegate { UpdateNumOfCards(); };

        LevelUpUI.confirmEvent += delegate { UpdateLevelUpIndicator(-1); };

        PlayerController.lifesModifiedEvent += UpdateLifes;
        PlayerController.levelUpEvent += delegate { UpdateLevelUpIndicator(1); };
        PlayerController.experienceModifiedEvent += UpdateExperienceBar;
    }

    private void OnDisable() 
    {
        CardController.cardAddedEvent -= delegate { UpdateNumOfCards(); };

        LevelUpUI.confirmEvent -= delegate { UpdateLevelUpIndicator(-1); };

        PlayerController.lifesModifiedEvent -= UpdateLifes;
        PlayerController.levelUpEvent -= delegate { UpdateLevelUpIndicator(1); };
        PlayerController.experienceModifiedEvent -= UpdateExperienceBar;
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

    public void UpdateExperienceBar(float experienceProgress) 
    {
        RectTransform rectTransform = experienceBar.transform as RectTransform;

        float newHeight = experienceBarMaxHeight * experienceProgress;

        rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, newHeight);
    }

    public void UpdateLevelUpIndicator(int modifier)
    {
        numOfCardsToChoose += modifier;

        levelUpIndicator.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = numOfCardsToChoose.ToString();

        levelUpIndicator.GetComponent<Animator>().SetBool("isOn", numOfCardsToChoose > 0);
    }

    public int GetNumOfCardsToChoose()
    {
        return this.numOfCardsToChoose;
    }
}
