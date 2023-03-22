using UnityEngine;

public interface IInstantiationService
{
    public GameObject InstantiateObject(GameObject original, Transform parent = null);
}