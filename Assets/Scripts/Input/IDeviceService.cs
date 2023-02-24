using UnityEngine;
using UnityEngine.InputSystem;

public interface IDeviceService
{
    public void OnDeviceChange(PlayerInput playerInput);

    public Vector3 GetAimDirection(bool normalize = false);

    public Vector2 GetMousePosition();

    public bool IsGamepadOnDeadZone();

    public bool IsGamepad();
}
