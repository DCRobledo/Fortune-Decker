using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    private InputActions inputActions;

    private GameObject player;

    private PlayerMovement playerMovement;
    private PlayerActions playerActions;
    private EntityGraphics playerGraphics;

    private Command moveButton;
    private Command dashButton;
    private Command useCardButton;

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

        playerMovement = player.GetComponent<PlayerMovement>();
        playerActions = player.GetComponent<PlayerActions>();
        playerGraphics = player.GetComponent<EntityGraphics>();

        // Construct command objects
        moveButton = new MoveCommand(playerMovement);
        dashButton = new DashCommand(playerMovement);
        useCardButton = new UseCardCommand(playerActions);
    }

    private void OnEnable() 
    {
        // Subscribe input actions to commands
        inputActions.Player.Dash.performed += context => dashButton.Execute();
        inputActions.Player.UseCard.performed += context => useCardButton.Execute();

        inputActions.Player.Movement.Enable();
        inputActions.Player.Dash.Enable();
        inputActions.Player.UseCard.Enable();
    }

    private void OnDisable() 
    {
        inputActions.Player.Movement.Disable();
        inputActions.Player.Dash.Disable();
        inputActions.Player.UseCard.Disable();
    }

    private void FixedUpdate() 
    {
        // Move player based on input direction
        movingDirection = inputActions.Player.Movement.ReadValue<Vector2>();
        moveButton.ExecuteWithParameters(new object[] {movingDirection.x, movingDirection.y});

        // Update animator
        playerGraphics.SetAnimatorBool("isMoving", movingDirection != Vector2.zero);
    }
}
