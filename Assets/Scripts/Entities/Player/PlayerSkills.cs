using System;
using System.Collections;

using UnityEngine;

public class PlayerSkills : EntitySkills
{
    public bool isOnCoolDown;

    private float coolDownReduction;

    public static Action<Card> cardUsedEvent;

    public void UseCard()
    {
        if(!isOnCoolDown && !CardController.instance.IsOnDiscardAnimation())
        {
            Card card = CardController.instance.GetActiveCard();
            CardGO cardGO = CardController.instance.GetActiveCardGO();

            if(card != null)
            {
                card.Execute();
                
                cardUsedEvent?.Invoke(card);

                if(card.IsExhausted())
                {
                    cardGO.GetComponent<Animator>().SetTrigger("discard");

                    card.Discard();
                }

                else
                {
                    cardGO.GetComponent<Animator>().SetTrigger("execute");
                }

                float coolDown = card.GetData().cooldown * (1 - coolDownReduction);

                if(coolDown > 0)
                {
                    StartCoroutine(CoolDown(coolDown));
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
