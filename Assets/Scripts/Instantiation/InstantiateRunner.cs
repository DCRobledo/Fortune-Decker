using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiateRunner : MonoBehaviour
{
    public void InstantiateObject(GameObject original, Transform transform, out GameObject resultObject)
    {
        resultObject = Instantiate(original, transform);
        
        Destroy(this.gameObject);
    }
}
