using UnityEngine;

public interface IParticlesService
{
    public ParticleSystem CreateParticleSystem(GameObject particlesGO, Transform targetTransform = null, bool playOnSpawn = true);

    public void PlayParticles(ParticleSystem particleSystem, Vector3 targetPosition = new Vector3());

    public void ClearParticles(ParticleSystem particleSystem);

    public void StopParticles(ParticleSystem particleSystem);
}