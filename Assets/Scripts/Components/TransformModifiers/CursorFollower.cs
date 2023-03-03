using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class CursorFollower : MonoBehaviour
{
    [SerializeField]
    private Camera mainCamera;

    private Transform playerTransform;

    [SerializeField] [Range(0.1f, 2f)]
    private float threshold = 1f;

    private IPauseService pauseService;
    private IGameFlowService gameFlowService;


    private void Start() 
    {
        playerTransform = PlayerController.instance.GetPlayerTransform();

        pauseService = ServiceLocator.instance.GetService<IPauseService>();
        gameFlowService = ServiceLocator.instance.GetService<IGameFlowService>();
    }

    private void Update() 
    {
        if(!pauseService.IsGamePaused() && gameFlowService.IsGameStarted())
        {
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector3 targetPosition = (playerTransform.position + mousePosition) / 2f;

            targetPosition.x = Mathf.Clamp(targetPosition.x, -threshold + playerTransform.position.x, threshold + playerTransform.position.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, -threshold + playerTransform.position.y, threshold + playerTransform.position.y);
            
            this.transform.position = targetPosition;
        }
    }
}
