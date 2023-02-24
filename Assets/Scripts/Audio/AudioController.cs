using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[DisallowMultipleComponent]
public class AudioController : MonoBehaviour
{
    public static AudioController instance;

    [SerializeField]
    private AudioMixer audioMixer;

    [SerializeField]
    private Sound[] sounds;


    private void Awake() 
    {
        instance = this;

        foreach (Sound sound in sounds)
        {
            AudioMixerGroup targetMixer = audioMixer.FindMatchingGroups("Master/" + sound.GetTargetMixer().ToString())[0];

            sound.SetSource(gameObject.AddComponent<AudioSource>(), targetMixer);

            sound.GetSource().playOnAwake = false;
        }
    }

    private void Start() 
    {
        ServiceLocator.instance.SetService<IAudioService>(new AudioHandler());
    }


    public Sound GetSound(string name)
    {
        Sound mySound = Array.Find(sounds, sound => sound.GetName().ToLower() == name.ToLower());

        if (mySound == null)
        {
            Debug.LogWarning($"[WARNING]: Sound {name} not found");
        }

        return mySound;
    }
}
