using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    private InputActions inputActions;
    private InputAction movement;

    private GameObject player;

    private EntityMovement playerMovement;
    private EntityGraphics playerGraphics;

    private Command moveButton;

    private Vector2 movingDirection;


    private void Awake() 
    {
        // Init the controller's instance
        instance = this;

        // Initialize the input system
        inputActions = new InputActions();
    }

    private void Start() 
    {
        // Get the player game object and its components
        player = GameObject.Find("player");

        playerMovement = player.GetComponent<EntityMovement>();
        playerGraphics = player.GetComponent<EntityGraphics>();

        // Construct command objects
        moveButton = new MoveCommand(playerMovement);
    }

    private void OnEnable() 
    {
        // Subscribe actions and movement to input
        movement = inputActions.Player.Movement;

        movement.Enable();
    }

    private void OnDisable() 
    {
        movement.Disable();
    }

    private void FixedUpdate() 
    {
        // Move player based on input direction
        movingDirection = movement.ReadValue<Vector2>();
        moveButton.ExecuteWithParameters(new object[] {movingDirection.x, movingDirection.y});

        // Update animator
        playerGraphics.SetAnimatorBool("isMoving", movingDirection != Vector2.zero);
    }
}
