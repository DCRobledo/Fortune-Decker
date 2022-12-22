using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGO : MonoBehaviour
{
    private string description;
    private int maxUsages;

    public void ImportProperties (CardSO cardSO) 
    {
        this.description = cardSO.description;
        this.maxUsages = cardSO.maxUsages;

        this.GetComponent<Image>().sprite = cardSO.cardSprite;
    }

    public string GetDescription() { return this.description; }
    public int GetMaxUsages() { return this.maxUsages; }
}
