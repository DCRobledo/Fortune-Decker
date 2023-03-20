using Cinemachine;

public interface ICameraService
{
    public void RegisterCamera(string name, CinemachineVirtualCamera camera);

    public void UnRegisterCamera(string name);

    public CinemachineVirtualCamera GetCamera(string name);

    public void SwitchToCamera(string name);

    public bool IsCameraActive(string name);

    public void ClearCameras();
}