using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesHandler : IParticlesService
{
    private IInstantiationService instantiationService;


    public ParticlesHandler()
    {
        instantiationService = ServiceLocator.instance.GetService<IInstantiationService>();
    }


    public ParticleSystem CreateParticleSystem(GameObject particlesGO, Transform targetTransform = null, bool playOnSpawn = true)
    {
        GameObject particleSystemGO = instantiationService.InstantiateObject(particlesGO, targetTransform);

        ParticleSystem particleSystem =  particleSystemGO.GetComponent<ParticleSystem>();

        if(playOnSpawn)
        {
            PlayParticles(particleSystem);
        }

        return particleSystem;
    }

    public void PlayParticles(ParticleSystem particleSystem, Vector3 targetPosition = new Vector3())
    {
        if(particleSystem == null)
        {
            Debug.LogWarning("[WARNING]: You are trying to play a null particle system");

            return;
        }

        particleSystem.gameObject.transform.position = targetPosition;

        particleSystem.Play();
    }

    public void ClearParticles(ParticleSystem particleSystem)
    {
        if(particleSystem == null)
        {
            Debug.LogWarning("[WARNING]: You are trying to clear a null particle system");

            return;
        }

        particleSystem.Clear();
    }

    public void StopParticles(ParticleSystem particleSystem)
    {
        if(particleSystem == null)
        {
            Debug.LogWarning("[WARNING]: You are trying to stop a null particle system");

            return;
        }

        particleSystem.Stop();
    }
}
