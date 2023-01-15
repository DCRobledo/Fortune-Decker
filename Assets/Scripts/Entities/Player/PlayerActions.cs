using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : EntityActions
{
    private bool isOnCoolDown;

    private float coolDownReduction;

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

                float coolDown = card.GetData().cooldown * (1 - coolDownReduction);

                if(coolDown > 0)
                {
                    StartCoroutine(CoolDown(card.GetData().cooldown));
                }
            }
        }
    }

    private IEnumerator CoolDown(float duration) 
    {
        isOnCoolDown = true;

        yield return new WaitForSeconds(duration);

        isOnCoolDown = false;
    }


    public float GetCoolDownReduction()
    {
        return this.coolDownReduction;
    }

    public void SetCoolDownReduction(float coolDownReduction)
    {
        this.coolDownReduction = coolDownReduction;
    }
}
