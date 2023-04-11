using System;
using UnityEngine;


[System.Serializable]
public abstract class Card
{
    protected CardSO dataSO;

    protected int usagesCount;

    protected IAudioService audioService;
    protected IParticlesService particlesService;

    public Action discardEvent;


    public virtual void Execute()
    {
        if(audioService == null)
        {
            this.audioService = ServiceLocator.instance.GetService<IAudioService>();
        }

        this.usagesCount--;

        if(GetData().soundName.Length > 0)
        {
            audioService.PlaySound(GetData().soundName);
        }
    }


    public virtual void Init()
    {
        this.usagesCount = GetData().maxUsages;
    }

    public virtual void Discard()
    {
        discardEvent?.Invoke();
    }

    public virtual void Reset() 
    {
        this.usagesCount = GetData().maxUsages;
    }


    public virtual bool IsExhausted()
    {
        return this.usagesCount <= 0;
    }

    public virtual CardSO GetData()
    {
        return this.dataSO;
    }

    public virtual int GetUsagesCount()
    {
        return this.usagesCount;
    }

    protected virtual ParticleSystem SpawnParticles(Transform parent)
    {
        if(GetData().cardParticles == null)
        {
            return null;
        }

        if(particlesService == null)
        {
            this.particlesService = ServiceLocator.instance.GetService<IParticlesService>();
        }
        
        return particlesService.CreateParticleSystem(GetData().cardParticles, parent, false);
    }
}