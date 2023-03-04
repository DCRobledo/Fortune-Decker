using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class AnimationEventIntermediary : MonoBehaviour
{
    public List<AnimationEventStruct> intermediaryEvents = new List<AnimationEventStruct>();

    private Dictionary<string, UnityEvent> eventsDictionary = new Dictionary<string, UnityEvent>();


    private void Start() 
    {
        foreach(AnimationEventStruct animationEventStruct in intermediaryEvents)
        {
            eventsDictionary.Add(animationEventStruct.name.ToLower(), animationEventStruct.m_Event);
        }
    }


    public void InvokeIntermediaryEvent(string name) 
    {
        UnityEvent targetEvent;

        if(!eventsDictionary.TryGetValue(name.ToLower(), out targetEvent))
        {
            Debug.LogWarning($"[WARNING]: The event {name} doesn't exist");

            return;
        }

        targetEvent?.Invoke();
    }
}
