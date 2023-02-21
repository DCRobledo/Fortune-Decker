using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilesPool : MonoBehaviour
{   
    public static ProjectilesPool instance;

    [SerializeField]
    private GameObject projectilePrefab;

    [SerializeField]
    private Queue<GameObject> projectilesPool = new Queue<GameObject>();

    [SerializeField]
    private int startSize = 2;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        for(int i = 0; i < startSize; i++)
        {
            EnqueueProjectile(Instantiate(projectilePrefab));
        }
    }


    public GameObject GetProjectile(Vector3 targetPosition = new Vector3(), bool activateObject = true)
    {
        if(!IsEmpty())
        {
            GameObject projectile = projectilesPool.Dequeue();

            projectile.transform.position = targetPosition;

            projectile.SetActive(activateObject);

            return projectile;
        }

        return Instantiate(projectilePrefab);
    }

    public void EnqueueProjectile(GameObject projectile)
    {
        projectilesPool.Enqueue(projectile);

        projectile.SetActive(false);
    }

    public bool IsEmpty()
    {
        return projectilesPool.Count <= 0;
    }
}
