using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardRepository : MonoBehaviour
{
    private static CardRepository Instance = null;
    public static CardRepository instance { get { return (CardRepository) Instance; }}

    [SerializeField]
    private List<Card> availableCards;
}