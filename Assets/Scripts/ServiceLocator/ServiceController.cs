using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class ServiceController : MonoBehaviour
{
    private void Start() 
    {
        ServiceLocator.instance.SetService<IPauseService>(new PauseHandler());

        ServiceLocator.instance.SetService<ICameraService>(new CameraSwitcher());

        ServiceLocator.instance.SetService<IInputService>(new InputHandler());

        ServiceLocator.instance.SetService<IDeviceService>(new DeviceHandler());

        ServiceLocator.instance.SetService<ICoroutineService>(new CoroutineHandler());

        ServiceLocator.instance.SetService<IGameFlowService>(new GameFlowHandler());

        ServiceLocator.instance.SetService<IBulletTimeService>(new BulletTimeSwitcher());

        ServiceLocator.instance.SetService<IInstantiationService>(new InstantiationHandler());

        ServiceLocator.instance.SetService<IParticlesService>(new ParticlesHandler());

        ServiceLocator.instance.SetService<IAudioService>(new AudioHandler());
    }
}
