using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class AnimationEventIntermediary : MonoBehaviour
{
    public List<UnityEvent> intermediaryEvents = new List<UnityEvent>();

    public void InvokeIntermediaryEvent(int index) 
    {
        intermediaryEvents[index]?.Invoke();
    }
}
