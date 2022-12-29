using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : EntityActions
{
    private bool isOnCoolDown;

    public static Action<Card> cardUsedEvent;

    public void UseCard()
    {
        if(!isOnCoolDown)
        {
            Card card = CardController.instance.GetActiveCard();

            if(card != null)
            {
                card.Execute();

                cardUsedEvent?.Invoke(card);

                if(card.IsExhausted())
                {
                    card.Discard();
                }

                StartCoroutine(CoolDown(card.GetData().cooldown));
            }
        }
    }

    private IEnumerator CoolDown(float duration) 
    {
        isOnCoolDown = true;

        yield return new WaitForSeconds(duration);

        isOnCoolDown = false;
    }
}
