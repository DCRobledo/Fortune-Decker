using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerAimRotator : MonoBehaviour
{
    private IPauseService pauseService;

    private void Start() 
    {
        pauseService = ServiceLocator.instance.GetService<IPauseService>();
    }

    private void Update() 
    {
        if(!pauseService.IsGamePaused() && (!DeviceHandler.instance.IsGamePad() || !DeviceHandler.instance.IsGamepadOnDeadZone()))
        {
            Vector2 aimDirection = DeviceHandler.instance.GetAimDirection(true);

            if(aimDirection.x > 0)
                this.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan(aimDirection.y / aimDirection.x) * Mathf.Rad2Deg);
            else 
                this.transform.localRotation = Quaternion.Euler(0, 0, 180 + Mathf.Atan(aimDirection.y / aimDirection.x) * Mathf.Rad2Deg);
        }
    }
}
