using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : EntityActions
{
    private bool isOnCoolDown;


    public void UseCard()
    {
        if(!isOnCoolDown)
        {
            ICard card = CardController.instance.GetActiveCard();

            if(card != null)
            {
                card.Execute();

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
