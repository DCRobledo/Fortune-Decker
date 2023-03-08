using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{   
    private GameObject objectPrefab;

    private Queue<GameObject> objectPool = new Queue<GameObject>();


    public ObjectPool(GameObject objectPrefab, int startSize) 
    {
        this.objectPrefab = objectPrefab;

        for(int i = 0; i < startSize; i++)
        {
            EnqueueObject(ServiceLocator.instance.GetService<IInstantiationService>().InstantiateObject(objectPrefab));
        }
    }


    public GameObject GetObject(Vector3 targetPosition = new Vector3(), bool activateObject = true, bool createNewIfEmpty = true)
    {
        if(!IsEmpty())
        {
            GameObject m_Object = objectPool.Dequeue();

            m_Object.transform.position = targetPosition;

            m_Object.SetActive(activateObject);

            return m_Object;
        }

        else if(createNewIfEmpty)
        {
            GameObject m_Object = ServiceLocator.instance.GetService<IInstantiationService>().InstantiateObject(objectPrefab);

            EnqueueObject(m_Object);

            return GetObject(targetPosition, activateObject);
        }

        return null;
    }

    public void EnqueueObject(GameObject objectToEnqueue)
    {
        objectPool.Enqueue(objectToEnqueue);

        objectToEnqueue.SetActive(false);
    }

    public bool IsEmpty()
    {
        return objectPool.Count <= 0;
    }
}
