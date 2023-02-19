using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerAimFollower : MonoBehaviour
{
    [SerializeField] [Range(1f, 10f)]
    private float speed;

    [SerializeField] [Range(0.5f, 10f)]
    private float maxDistanceFromPlayer;

    private IDeviceService deviceService;

    private void Start() 
    {
        deviceService = ServiceLocator.instance.GetService<IDeviceService>();
    }

    private void Update()
    {
        if(deviceService.IsGamepad())
        {
            Vector3 newPosition = this.transform.position + deviceService.GetAimDirection() * speed * 0.05f;

            if(!IsOutOfRange(newPosition))
            {
                this.transform.position = newPosition;
            }
        }

        else
        {
            this.transform.position = deviceService.GetMousePosition();
        }
    }

    private bool IsOutOfRange(Vector3 newPosition)
    {
    
        return Vector3.Distance(newPosition, PlayerController.instance.GetPlayerPosition()) >= maxDistanceFromPlayer;
    }
}
