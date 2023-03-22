using System;
using UnityEngine;


[System.Serializable]
public abstract class Card
{
    protected CardSO dataSO;

    protected int usagesCount;

    protected IAudioService audioService;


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
        CardController.instance.DiscardActiveCard();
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

    protected virtual GameObject SpawnParticles(Transform parent)
    {
        return ServiceLocator.instance.GetService<IInstantiationService>().InstantiateObject(GetData().cardParticles, parent);
    }
}