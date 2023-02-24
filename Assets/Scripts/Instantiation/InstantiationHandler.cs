using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiationHandler : IInstantiationService
{
    public GameObject InstantiateObject(GameObject original, Transform transform = null)
    {
        GameObject instantiateRunner = new GameObject();

        InstantiateRunner instantiateComponent = instantiateRunner.AddComponent<InstantiateRunner>();

        GameObject resultObject;

        instantiateComponent.InstantiateObject(original, transform, out resultObject);

        return resultObject;  
    }
}
