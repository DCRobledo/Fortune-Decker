using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
	public static EnemyController instance;

	[SerializeField]
    private GameObject enemyPrefab;

	IEnemyFactory enemyFactory;
	List<GameObject> enemiesInGame;

    private void Awake() 
    {
        // Init the controller's instance
        instance = this;
    }

	private void Start() {
		enemyFactory = new SkullEnemyFactory();
	}

	public void SpawnEnemy()
	{
		Debug.Log("EnemyController: SpawnEnemy");
		//ALL SPAWNING AND ENEMY ASSIGNATION SHOULD BE DONE IN FACTORY
		GameObject enemyInstantiated = (Instantiate(enemyPrefab));
		enemiesInGame.Add(enemyInstantiated);
		enemyInstantiated.GetComponent<EnemyGO>().ImportProperties(enemyFactory.CreateEnemy());
	}
}
