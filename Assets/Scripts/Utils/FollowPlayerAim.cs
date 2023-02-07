using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class FollowPlayerAim : MonoBehaviour
{
    [SerializeField] [Range(1f, 10f)]
    private float speed;

    [SerializeField] [Range(0.5f, 10f)]
    private float maxDistanceFromPlayer;

    private void Update()
    {
        if(PlayerController.instance.isGamepad)
        {
            Vector3 newPosition = this.transform.position + PlayerController.instance.GetAimDirection() * speed * 0.05f;

            if(!IsOutOfRange(newPosition))
            {
                this.transform.position = newPosition;
            }
        }

        else
        {
            this.transform.position = PlayerController.instance.GetMousePosition();
        }
    }

    private bool IsOutOfRange(Vector3 newPosition)
    {
    
        return Vector3.Distance(newPosition, PlayerController.instance.GetPlayerPosition()) >= maxDistanceFromPlayer;
    }
}
