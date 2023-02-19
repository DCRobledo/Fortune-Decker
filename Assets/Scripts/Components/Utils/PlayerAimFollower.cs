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

    private void Update()
    {
        if(DeviceHandler.instance.IsGamePad())
        {
            Vector3 newPosition = this.transform.position + DeviceHandler.instance.GetAimDirection() * speed * 0.05f;

            if(!IsOutOfRange(newPosition))
            {
                this.transform.position = newPosition;
            }
        }

        else
        {
            this.transform.position = DeviceHandler.instance.GetMousePosition();
        }
    }

    private bool IsOutOfRange(Vector3 newPosition)
    {
    
        return Vector3.Distance(newPosition, PlayerController.instance.GetPlayerPosition()) >= maxDistanceFromPlayer;
    }
}
