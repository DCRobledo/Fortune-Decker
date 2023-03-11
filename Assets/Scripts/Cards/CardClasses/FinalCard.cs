using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class FinalCard : Card
{
    public FinalCard(CardSO dataSO)
    {
        this.dataSO = dataSO;

        base.Init();
    }


    public override void Execute()
    {
        ServiceLocator.instance.GetService<ICoroutineService>().RunCoroutine(FinalCardSequence());

        base.Execute();
    }

    private IEnumerator FinalCardSequence()
    {
        // Stop game
        ServiceLocator.instance.GetService<IGameFlowService>().SetIsGameStarted(false);

        // Fade out music
        ServiceLocator.instance.GetService<IAudioService>().FadeOutSound("regular_music", 1f);

        // Stop both player and enemies movement
        ServiceLocator.instance.GetService<IInputService>().OnDisableInput();
        EnemyController.instance.StopAllEnemies();

        yield return new WaitForSeconds(1f);

        // Make player look down
        PlayerController.instance.GetPlayerComponent<PlayerGraphics>().SetMovingAnimation(new Vector2(0, -1f));

        yield return new WaitForSeconds(1f);

        // Play final card animation
        GameObject finalCardGO = ServiceLocator.instance.GetService<IInstantiationService>().InstantiateObject(CardController.instance.GetCardPrefab(), HUD.instance.transform);
        finalCardGO.GetComponent<CardGO>().ImportProperties(GetData());
        finalCardGO.GetComponent<Animator>().enabled = true;

        // Play final card SFX
        ServiceLocator.instance.GetService<IAudioService>().PlaySound("evil_laugh");

        float animationDuration = finalCardGO.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0)[0].clip.length;
        yield return new WaitForSeconds(animationDuration);

        // Play player win animation
        PlayerController.instance.GetPlayerComponent<PlayerGraphics>().SetAnimatorTrigger("win");

        // Kill all enemies, one by one
        List<GameObject> enemies = EnemyController.instance.GetEnemiesGO();

        foreach(GameObject enemy in enemies)
        {
            EnemyController.instance.DestroyEnemy(enemy);

            ServiceLocator.instance.GetService<IAudioService>().PlaySound("enemy_hit");

            yield return new WaitForSeconds(1f);
        }

        // End game
        ServiceLocator.instance.GetService<IGameFlowService>().OnEndSequence(true, CardController.instance.GetNumOfCards());
    }


    public new FinalCardSO GetData()
    {
        return this.dataSO as FinalCardSO;
    }
}