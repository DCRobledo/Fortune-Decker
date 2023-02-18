using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateWithPlayerAim : MonoBehaviour
{
    private void Update() 
    {
        if(!PauseSwitcher.instance.IsGamePaused() && (!DeviceHandler.instance.isGamepad || !DeviceHandler.instance.IsGamepadOnDeadZone()))
        {
            Vector2 aimDirection = DeviceHandler.instance.GetAimDirection(true);

            if(aimDirection.x > 0)
                this.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan(aimDirection.y / aimDirection.x) * Mathf.Rad2Deg);
            else 
                this.transform.localRotation = Quaternion.Euler(0, 0, 180 + Mathf.Atan(aimDirection.y / aimDirection.x) * Mathf.Rad2Deg);
        }
    }
}
