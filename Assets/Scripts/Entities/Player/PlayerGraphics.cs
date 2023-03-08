using System;
using System.Collections;
using UnityEngine;

public class PlayerGraphics : EntityGraphics
{
    private IInputService inputService;
    
    private bool isOnRecovery;

    private void Start() 
    {
        inputService = ServiceLocator.instance.GetService<IInputService>();
    }

    private void Update() 
    {
        SetMovingAnimation(inputService.GetMovingDirection());
    }

    public void PlayRecoveryAnimation(float duration)
    {
        StartCoroutine(RecoveryAnimationController(duration));
    }

    private IEnumerator RecoveryAnimation()
    {
        int loopGuard = 0;

        while(loopGuard <= 1000 && isOnRecovery)
        {
            spriteRenderer.enabled = false;

            yield return new WaitForSeconds(0.25f);

            spriteRenderer.enabled = true;

            yield return new WaitForSeconds(0.25f);

            loopGuard++;
        }
    }

    private IEnumerator RecoveryAnimationController(float duration)
    {
        isOnRecovery = true;

        StartCoroutine(RecoveryAnimation());

        yield return new WaitForSeconds(duration);

        isOnRecovery = false;
    }
}
