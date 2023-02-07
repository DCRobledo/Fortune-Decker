using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    private InputActions inputActions;

    private GameObject player;

    private Transform aimRotator;

    private PlayerMovement playerMovement;
    private PlayerSkills playerSkills;
    private EntityGraphics playerGraphics;

    private Command moveButton;
    private Command dashButton;
    private Command useCardButton;
    private Command changeCardButton;
    private Command pauseButton;
    private Command chooseNewCardButton;

    private Command navigateMenuButton;
    private Command confirmOptionButton;

    private float extraDamage = 1f;

    private int lifes = 3;

    private int playerLevel = 1;

    private int experience;
    private int experiencePerLevel;

    public int dashModifierCounter;

    private Vector2 movingDirection;

    public bool isGamepad;

    private Dictionary<Stat, float> statsEffects = new Dictionary<Stat, float>();
    private Dictionary<Stat, float> statsValues = new Dictionary<Stat, float>();

    public static Action levelUpEvent;
    public static Action<int> lifesModifiedEvent;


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
        aimRotator = player.transform.GetChild(0);

        playerMovement = player.GetComponent<PlayerMovement>();
        playerSkills = player.GetComponent<PlayerSkills>();
        playerGraphics = player.GetComponent<EntityGraphics>();

        // Construct command objects
        moveButton = new MoveCommand(playerMovement);
        dashButton = new DashCommand(playerMovement);
        useCardButton = new UseCardCommand(playerSkills);
        changeCardButton = new ChangeCardCommand();
        pauseButton = new PauseCommand();
        chooseNewCardButton = new ChooseNewCardCommand();

        navigateMenuButton = new NagivateMenuCommand();
        confirmOptionButton = new ConfirmOptionCommand();
    }


    private void OnEnable() 
    {
        EnableInput();

        // Subscribe input actions to commands
        inputActions.Player.Dash.performed += context => dashButton.Execute();

        inputActions.Player.UseCard.performed += context => useCardButton.Execute();
        inputActions.Player.UseCard.canceled += context =>  GameController.instance.ExitBulletTime();

        inputActions.Player.NextCard.performed += context => changeCardButton.ExecuteWithParameters(1);
        inputActions.Player.PrevCard.performed += context => changeCardButton.ExecuteWithParameters(-1);
        inputActions.Player.Scroll.performed += context => changeCardButton.ExecuteWithParameters(inputActions.Player.Scroll.ReadValue<Vector2>()[1]);

        inputActions.Player.Pause.performed += context => pauseButton.Execute();
        inputActions.Player.ChooseNewCard.performed += context => chooseNewCardButton.Execute();

        inputActions.UI.NavigateMenu.performed += context => navigateMenuButton.ExecuteWithParameters(inputActions.UI.NavigateMenu.ReadValue<Vector2>());
        inputActions.UI.ConfirmOption.performed += context => confirmOptionButton.Execute();

        // UI navigation is only enabled when we open up any UI
        inputActions.UI.NavigateMenu.Enable();
        inputActions.UI.ConfirmOption.Enable();
        inputActions.UI.Disable();

        // Subscribe graphics to movement events
        PlayerMovement.dashEvent += delegate { playerGraphics.SetAnimatorTrigger("dash"); };

        // Subscribe pause and unpause events
        GameController.pauseEvent += DisableInput;
        GameController.unPauseEvent += EnableInput;
    }

    private void EnableInput()
    {
        inputActions.Player.Movement.Enable();
        inputActions.Player.Aim.Enable();
        inputActions.Player.Dash.Enable();
        inputActions.Player.UseCard.Enable();
        inputActions.Player.Scroll.Enable();
        inputActions.Player.NextCard.Enable();
        inputActions.Player.PrevCard.Enable();
        inputActions.Player.Pause.Enable();
        inputActions.Player.ChooseNewCard.Enable();
    }

    private void OnDisable() 
    {
        DisableInput();

        PlayerMovement.dashEvent -= delegate { playerGraphics.SetAnimatorTrigger("dash"); };

        GameController.pauseEvent -= DisableInput;
        GameController.unPauseEvent -= EnableInput;
    }

    private void DisableInput()
    {
        inputActions.Player.Movement.Disable();
        inputActions.Player.Aim.Disable();
        inputActions.Player.Dash.Disable();
        inputActions.Player.UseCard.Disable();
        inputActions.Player.NextCard.Disable();
        inputActions.Player.PrevCard.Disable();
        inputActions.Player.ChooseNewCard.Disable();

        inputActions.UI.NavigateMenu.Disable();
        inputActions.UI.ConfirmOption.Disable();
    }

    public void ToggleUIInput(bool setActive)
    {
        if(setActive)
        {
            inputActions.UI.Enable();
        }
        else
        {
            inputActions.UI.Disable();
        }
    }


    private void Update() 
    {
        // Rotate aim point
        if(!GameController.instance.IsGamePaused() && (!isGamepad || !IsGamepadOnDeadZone()))
        {
            Vector2 aimDirection = GetAimDirection(true);

            if(aimDirection.x > 0)
                aimRotator.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan(aimDirection.y / aimDirection.x) * Mathf.Rad2Deg);
            else 
                aimRotator.transform.localRotation = Quaternion.Euler(0, 0, 180 + Mathf.Atan(aimDirection.y / aimDirection.x) * Mathf.Rad2Deg);
        }

        // PLACEHOLDER
        if (Input.GetKeyDown(KeyCode.Q))
        {
            LevelUp();
        }
    }

    private void FixedUpdate() 
    {
        // Move player based on input direction
        movingDirection = inputActions.Player.Movement.ReadValue<Vector2>();
        moveButton.ExecuteWithParameters(new object[] {movingDirection.x, movingDirection.y});

        // Update animator
        if(movingDirection != Vector2.zero)
        {
            playerGraphics.SetAnimatorFloat("horizontal", movingDirection.normalized.x);
            playerGraphics.SetAnimatorFloat("vertical", movingDirection.normalized.y);
        }
        
        playerGraphics.SetAnimatorBool("isMoving", movingDirection != Vector2.zero);
    }


    public void OnDeviceChange(PlayerInput playerInput)
    {
        isGamepad = playerInput.currentControlScheme == "Gamepad";

        Cursor.visible = !isGamepad;
    }

    public Vector3 GetAimDirection(bool normalize = false)
    {
        Vector2 aimDirection = inputActions.Player.Aim.ReadValue<Vector2>();

        if(!isGamepad)
        {
            Camera mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
            Vector3 targetPosition = mainCamera.ScreenToWorldPoint(aimDirection);

            aimDirection = targetPosition -  player.transform.position;
        }

        if(normalize)
        {
            aimDirection.Normalize();
        }

        return aimDirection;
    }

    public Vector2 GetMousePosition()
    {
        Vector2 aimDirection = inputActions.Player.Aim.ReadValue<Vector2>();

        Camera mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

        Vector3 targetPosition = mainCamera.ScreenToWorldPoint(aimDirection);

        return targetPosition;
    }

    public bool IsGamepadOnDeadZone()
    {
        Vector2 aimDirection = inputActions.Player.Aim.ReadValue<Vector2>();
        return !(Mathf.Abs(aimDirection.x) > .1f || Mathf.Abs(aimDirection.y) > .1f);
    }


    private void LevelUp()
    {
        playerLevel++;

        levelUpEvent?.Invoke();
    }


    public void ModifySpeed(float modifier, int duration)
    {
        // Store original value
        statsValues[Stat.SPEED] = playerMovement.GetSpeed();

        // Modify the stat
        playerMovement.SetSpeed((int) (playerMovement.GetSpeed() * modifier));

        // Record the effect in the dictionary
        statsEffects[Stat.SPEED] = duration + 1;

        // Create delegate for reset
        if(duration > 0)
        {
            CardController.cardDiscartedEvent += delegate 
            {
                statsEffects[Stat.SPEED]--;

                if(statsEffects[Stat.SPEED] <= 0)
                {
                    playerMovement.SetSpeed((int) statsValues[Stat.SPEED]);
                }
            };
        }
    }

    public void ModifyExtraDamage(float modifier, int duration)
    {
        // Store original value
        statsValues[Stat.DAMAGE] = this.extraDamage;

        // Modify the stat
        this.extraDamage = modifier;

        // Record the effect in the dictionary
        statsEffects[Stat.DAMAGE] = duration + 1;

        // Create delegate for reset
        if(duration > 0)
        {
            CardController.cardDiscartedEvent += delegate 
            {
                statsEffects[Stat.DAMAGE]--;

                if(statsEffects[Stat.DAMAGE] <= 0)
                {
                    this.extraDamage = statsValues[Stat.DAMAGE];
                }
            };
        }
    }

    public void ModifyCoolDownReduction(float modifier, int duration)
    {
        // Store original value
        statsValues[Stat.COOLDOWN] = playerSkills.GetCoolDownReduction();

        // Modify the stat
        playerSkills.SetCoolDownReduction((int) (playerSkills.GetCoolDownReduction() + modifier));

        // Record the effect in the dictionary
        statsEffects[Stat.COOLDOWN] = duration + 1;

        // Create delegate for reset
        if(duration > 0)
        {
            CardController.cardDiscartedEvent += delegate 
            {
                statsEffects[Stat.COOLDOWN]--;

                if(statsEffects[Stat.COOLDOWN] <= 0)
                {
                    playerSkills.SetCoolDownReduction((int) statsValues[Stat.COOLDOWN]);
                }
            };
        }
    }

    public void ModifyLifes(int modifier)
    {
        this.lifes += modifier;

        if(this.lifes > 3)
        {
            this.lifes = 3;
        }

        lifesModifiedEvent?.Invoke(GetLifes());
    }
        
    public void ModifyDash(RuntimeAnimatorController animatorController, int duration)
    {
        playerMovement.SetDashAnimator(animatorController);
        
        dashModifierCounter = duration + 1;

        // Create delegate for reset
        if(duration > 0)
        {
            CardController.cardDiscartedEvent += delegate 
            {
                dashModifierCounter--;

                if(dashModifierCounter <= 0)
                {
                    playerMovement.ResetDash();
                }
            };
        }
    }


    public int GetPlayerLevel()
    {
        return this.playerLevel;
    }

    public float GetExtraDamage()
    {
        return this.extraDamage;
    }

    public float GetExperienceProgress()
    {
        return Mathf.InverseLerp(experiencePerLevel, 0, experience);
    }

    public int GetLifes()
    {
        return this.lifes;
    }

    public Transform GetPlayerTransform()
    {
        return player.transform;
    }

    public Vector3 GetPlayerPosition()
    {
        return this.player.transform.position;
    }
}