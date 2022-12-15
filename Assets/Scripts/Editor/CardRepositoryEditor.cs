using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(CardRepository))]
public class CardRepositoryEditor : Editor
{
    CardRepository cardRepository;

    private void OnEnable() 
    {
        cardRepository = target as CardRepository;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // TODO: Show/Hide properties depending on card type

        serializedObject.ApplyModifiedProperties();

        base.OnInspectorGUI();
    }

    private void DrawCard(Card card)
    {
        // PLACEHOLDER
        Debug.Log(card.GetCardType());
    }
}