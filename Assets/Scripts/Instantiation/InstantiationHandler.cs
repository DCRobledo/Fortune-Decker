using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiationHandler : IInstantiationService
{
    public GameObject InstantiateObject(GameObject original, Transform parent = null)
    {
        GameObject instantiateRunner = new GameObject();

        InstantiateRunner instantiateComponent = instantiateRunner.AddComponent<InstantiateRunner>();

        GameObject resultObject;

        instantiateComponent.InstantiateObject(original, parent, out resultObject);

        return resultObject;  
    }
}
