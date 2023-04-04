using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class EndMenuUI : MonoBehaviour
{
    public static EndMenuUI instance;

    [SerializeField]
    private TextMeshProUGUI gameOverText;

    [SerializeField]
    private TextMeshProUGUI numOfCardsText;


    private void Awake() 
    {
        instance = this;
    }


    public void OnGameOver(bool isWin)
    {
        gameOverText.text = isWin ? "YOU WON!" : "GAME OVER";

        int numOfCards = CardController.instance.GetNumOfCards();

        numOfCardsText.text = $"{numOfCards}/100";
    }
}
