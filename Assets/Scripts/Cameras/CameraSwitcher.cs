using System;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraSwitcher : ICameraService
{
    private Dictionary<string, CinemachineVirtualCamera> cameras = new Dictionary<string, CinemachineVirtualCamera>();

    private CinemachineVirtualCamera activeCamera = null;


    public void RegisterCamera(string name, CinemachineVirtualCamera camera)
    {
        if(!cameras.ContainsKey(name))
        {
            cameras.Add(name, camera);
        }
    }

    public void UnRegisterCamera(string name)
    {
        if(cameras.ContainsKey(name))
        {
            cameras.Remove(name);
        }
    }

    public CinemachineVirtualCamera GetCamera(string name)
    {
        if (!cameras.TryGetValue(name, out var camera))
        {
            throw new Exception($"[ERROR]: Camera {name} not found");
        }

        return camera;
    }

    public void SwitchToCamera(string name)
    {
        CinemachineVirtualCamera camera = GetCamera(name);

        camera.Priority = 10;
        activeCamera = camera;

        foreach(KeyValuePair<string, CinemachineVirtualCamera> entry in cameras)
        {
            if(entry.Key != name)
            {
                entry.Value.Priority = 0;
            }
        }
    }

    public bool IsCameraActive(string name)
    {
        return GetCamera(name) == activeCamera;
    }

    public void ClearCameras()
    {
        cameras.Clear();
    }
}
