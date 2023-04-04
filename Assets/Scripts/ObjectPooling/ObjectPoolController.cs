using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolController : MonoBehaviour
{
    public static ObjectPoolController instance;

    [SerializeField]
    private List<ObjectPoolStruct> poolsToCreate = new List<ObjectPoolStruct>();

    private Dictionary<ObjectPoolType, ObjectPool> objectPools;


    private void Start() 
    {
        instance = this;

        objectPools = new Dictionary<ObjectPoolType, ObjectPool>();

        foreach(ObjectPoolStruct objectPoolStruct in poolsToCreate)
        {
            InitPool(objectPoolStruct.objectPoolType, objectPoolStruct.objectPrefab, objectPoolStruct.startSize);
        }
    }
    

    public void InitPool(ObjectPoolType objectPoolType, GameObject objectPrefab, int startSize = 10)
    {
        ObjectPool objectPool;

        if(objectPools.TryGetValue(objectPoolType, out objectPool))
        {
            throw new Exception($"[ERROR]: Object Pool for {objectPrefab} has been already created before");
        }

        objectPools.Add(objectPoolType, new ObjectPool(objectPrefab, startSize));
    }

    public ObjectPool GetPool(ObjectPoolType objectPoolType)
    {
        ObjectPool objectPool;

        if(!objectPools.TryGetValue(objectPoolType, out objectPool))
        {
            throw new Exception($"[ERROR]: Object Pool for {objectPoolType} not found");
        }

        return objectPool;
    }

    public void ClearAllPools()
    {
        foreach(ObjectPoolStruct objectPoolStruct in poolsToCreate)
        {
            ClearPool(objectPoolStruct.objectPoolType);
        }
    }

    public void ClearPool(ObjectPoolType objectPoolType)
    {
        ObjectPool objectPool;

        if(!objectPools.TryGetValue(objectPoolType, out objectPool))
        {
            throw new Exception($"[ERROR]: Object Pool for {objectPoolType} not found");
        }

        while(!objectPool.IsEmpty())
        {
            Destroy(objectPool.GetObject(Vector3.zero, false, false));
        }
    }
}