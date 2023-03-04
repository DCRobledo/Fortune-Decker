using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class AnimationEventIntermediary : MonoBehaviour
{
    public UnityEvent intermediaryEvent;

    public void InvokeIntermediaryEvent() 
    {
        intermediaryEvent?.Invoke();
    }
}
