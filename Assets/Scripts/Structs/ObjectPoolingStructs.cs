using System;
using UnityEngine;

[Serializable]
public struct ObjectPoolStruct
{
    public ObjectPoolType objectPoolType;

    public GameObject objectPrefab;

    [Range(1, 50)]
    public int startSize;
}