using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerVFX : MonoBehaviour
{
    [SerializeField]
    private GameObject levelUpParticles;


    private void OnEnable() 
    {
        PlayerController.levelUpEvent += delegate { SpawnParticles(levelUpParticles); };
    }

    private void OnDisbale() 
    {
        PlayerController.levelUpEvent -= delegate { SpawnParticles(levelUpParticles); };
    }


    private void SpawnParticles(GameObject particles)
    {
        Instantiate(particles, this.transform);
    }
}
