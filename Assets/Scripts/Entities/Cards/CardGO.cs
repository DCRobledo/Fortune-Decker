using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class CardGO : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI chargesText;

    private string description;


    public void ImportProperties(CardSO cardSO) 
    {
        this.description = cardSO.description;

        UpdateChargesText(cardSO.maxUsages);

        this.GetComponent<Image>().sprite = cardSO.cardSprite;
    }


    public void UpdateChargesText(int maxUsages)
    {
        if(maxUsages > 1)
        {
            chargesText.text = $"{maxUsages} charges";
        }

        else
        {
            chargesText.text = "";
        }
    }

    public void UpdateChargesText(int usagesCount, int maxUsages)
    {
        if(maxUsages > 1)
        {
            chargesText.text = $"{usagesCount}/{maxUsages}";
        }

        else
        {
            chargesText.text = "";
        }
    }


    public string GetDescription() 
    { 
        return this.description;
    }
}
