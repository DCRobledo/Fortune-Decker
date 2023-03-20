using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

[DisallowMultipleComponent]
public class CameraController : MonoBehaviour
{
    public static CameraController instance;

    [SerializeField]
    private Camera mainCamera;

    [SerializeField]
    private List<CinemachineVirtualCamera> virtualCameras = new List<CinemachineVirtualCamera>();

    private ICameraService cameraService;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        ServiceLocator.instance.SetService<ICameraService>(new CameraSwitcher());

        cameraService = ServiceLocator.instance.GetService<ICameraService>();

        foreach(CinemachineVirtualCamera virtualCamera in virtualCameras)
        {
            cameraService.RegisterCamera(virtualCamera.gameObject.name, virtualCamera);
        }
    }

    private void OnDisable() 
    {
        cameraService.ClearCameras();
    }

    public Camera GetMainCamera()
    {
        return this.mainCamera;
    }
}
