using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiateRunner : MonoBehaviour
{
    public void InstantiateObject(GameObject original, Transform parent, out GameObject resultObject)
    {
        resultObject = Instantiate(original, parent);
        
        Destroy(this.gameObject);
    }
}
