using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class AOEGraphics : MonoBehaviour
{
    public void AnimationEventDestroy()
    {
        Destroy(this.gameObject);
    }
}
