using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardRepository : MonoBehaviour
{
    private static CardRepository Instance = null;
    public static CardRepository instance { get { return (CardRepository) Instance; }}

    private List<Card> availableCards;

    [SerializeField]
    private List<ShootCard> shootCards;

    [SerializeField]
    private List<AOECard> AOECards;

    [SerializeField]
    private List<EffectCard> effectCards;

    [SerializeField]
    private List<SpecialCard> specialCards;

    [SerializeField]
    private List<FinalCard> finalCards;
}