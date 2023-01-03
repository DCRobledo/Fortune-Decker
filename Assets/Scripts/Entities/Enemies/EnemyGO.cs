using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGO : MonoBehaviour
{
    private string description;


    public void ImportProperties(EnemySO enemySO) 
    {
        this.description = enemySO.description;

        this.GetComponent<SpriteRenderer>().sprite = enemySO.enemySprite;
    }
}
