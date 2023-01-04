using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGraphics : EntityGraphics
{
    public void InitializeEnemyGraphics(EnemyType enemyType)
    {
        if (animator != null) 
        {
            try {animator.Play(enemyType.ToString().ToLower() + "_anim", 1);}
            catch(Exception ex) {Debug.LogWarning("Enemy " + enemyType.ToString() + " animation unable to load: " + ex.Message);}
        }
        else
            Debug.LogWarning("Enemy " +  enemyType.ToString() + " animator not found.");
    }
}
