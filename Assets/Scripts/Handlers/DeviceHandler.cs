using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeviceHandler
{
    public static DeviceHandler instance { get { if(m_Instance == null) { m_Instance = new DeviceHandler(); } return m_Instance; } }
    private static DeviceHandler m_Instance;

    private bool isGamepad;

    private Vector2 aimDirection = Vector2.zero;

    private IInputService inputService;


    public DeviceHandler()
    {
        this.inputService = ServiceLocator.instance.GetService<IInputService>();
    }


    public void OnDeviceChange(PlayerInput playerInput)
    {
        if(inputService == null)
        {
            this.inputService = ServiceLocator.instance.GetService<IInputService>();
        }

        isGamepad = playerInput.currentControlScheme == "Gamepad";

        Cursor.visible = !isGamepad;
    }

    public Vector3 GetAimDirection(bool normalize = false)
    {
        if(!IsGamepadOnDeadZone())
        {
            aimDirection = inputService.GetAimDirection();
        }

        if(!isGamepad)
        {
            Camera mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
            Vector3 targetPosition = mainCamera.ScreenToWorldPoint(aimDirection);

            aimDirection = targetPosition - PlayerController.instance.GetPlayerPosition();
        }

        if(normalize)
        {
            aimDirection.Normalize();
        }

        return aimDirection;
    }

    public Vector2 GetMousePosition()
    {
        Vector2 aimDirection = inputService.GetAimDirection();

        Camera mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

        Vector3 targetPosition = mainCamera.ScreenToWorldPoint(aimDirection);

        return targetPosition;
    }

    public bool IsGamepadOnDeadZone()
    {
        Vector2 aimDirection = inputService.GetAimDirection();

        return !(Mathf.Abs(aimDirection.x) > .1f || Mathf.Abs(aimDirection.y) > .1f);
    }


    public bool IsGamePad()
    {
        return this.isGamepad;
    }
}
