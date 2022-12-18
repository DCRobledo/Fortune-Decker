using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGO : MonoBehaviour
{
    private string description;
    private int maxUsages;

    public void ImportProperties (Card card) 
    {
        this.description = card.GetDescription();
        this.maxUsages = card.GetMaxUsages();

        this.GetComponent<Image>().sprite = card.GetSprite();
    }

    public string GetDescription() { return this.description; }
    public int GetMaxUsages() { return this.maxUsages; }
}
