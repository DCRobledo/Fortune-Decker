using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
	public static EnemyController instance;

	IEnemyFactory enemyFactory;

    private void Awake() 
    {
        // Init the controller's instance
        instance = this;
    }

	private void Start() {
		enemyFactory = new BasicEnemyFactory();
	}

	public void SpawnEnemy()
	{
		Debug.Log("EnemyController: SpawnEnemy");
		enemyFactory.CreateEnemy();
	}
}
