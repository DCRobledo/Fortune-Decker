using UnityEngine;

public class InputHandler : IInputService
{
    private InputActions inputActions;

    private Command moveButton;
    private Command dashButton;
    private Command useCardButton;
    private Command changeCardButton;
    private Command pauseButton;
    private Command chooseNewCardButton;
    private Command navigateMenuButton;
    private Command confirmOptionButton;

    private Vector2 movingDirection;


    public InputHandler()
    {
        // Initialize the input system
        inputActions = new InputActions();

        // Construct command objects
        moveButton = new MoveCommand(PlayerController.instance.GetPlayerComponent<PlayerMovement>());
        dashButton = new DashCommand(PlayerController.instance.GetPlayerComponent<PlayerMovement>());
        useCardButton = new UseCardCommand();
        changeCardButton = new ChangeCardCommand();
        pauseButton = new PauseCommand();
        chooseNewCardButton = new ChooseNewCardCommand();

        navigateMenuButton = new NagivateMenuCommand();
        confirmOptionButton = new ConfirmOptionCommand();

        OnEnableInput();
    }


    public void OnEnableInput() 
    {
        EnableInput();

        // Subscribe input actions to commands
        inputActions.Player.Dash.performed += context => dashButton.Execute();

        inputActions.Player.UseCard.performed += context => useCardButton.Execute();
        inputActions.Player.UseCard.canceled += context =>  ServiceLocator.instance.GetService<IBulletTimeService>().ExitBulletTime();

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

        // Subscribe pause and unpause events
        PauseHandler.pauseEvent += DisableInput;
        PauseHandler.unPauseEvent += EnableInput;
    }

    public void OnDisableInput() 
    {
        inputActions.Player.Dash.performed -= context => dashButton.Execute();

        inputActions.Player.UseCard.performed -= context => useCardButton.Execute();
        inputActions.Player.UseCard.canceled -= context =>  ServiceLocator.instance.GetService<IBulletTimeService>().ExitBulletTime();

        inputActions.Player.NextCard.performed -= context => changeCardButton.ExecuteWithParameters(1);
        inputActions.Player.PrevCard.performed -= context => changeCardButton.ExecuteWithParameters(-1);
        inputActions.Player.Scroll.performed -= context => changeCardButton.ExecuteWithParameters(inputActions.Player.Scroll.ReadValue<Vector2>()[1]);

        inputActions.Player.Pause.performed -= context => pauseButton.Execute();
        inputActions.Player.ChooseNewCard.performed -= context => chooseNewCardButton.Execute();

        inputActions.UI.NavigateMenu.performed -= context => navigateMenuButton.ExecuteWithParameters(inputActions.UI.NavigateMenu.ReadValue<Vector2>());
        inputActions.UI.ConfirmOption.performed -= context => confirmOptionButton.Execute();

        DisableInput();

        PauseHandler.pauseEvent -= DisableInput;
        PauseHandler.unPauseEvent -= EnableInput;

        inputActions.UI.NavigateMenu.Disable();
        inputActions.UI.ConfirmOption.Disable();
    }

    public void TogglePlayerInput(bool setActive)
    {
        if(setActive)
        {
            inputActions.Player.Enable();
        }
        else
        {
            inputActions.Player.Disable();
        }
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

    public Vector2 GetMovingDirection()
    {
        return inputActions.Player.Movement.ReadValue<Vector2>();
    }

    public Vector2 GetAimDirection()
    {
        return inputActions.Player.Aim.ReadValue<Vector2>();
    }

    public InputActions GetInputActions()
    {
        return this.inputActions;
    }

    public MoveCommand GetMoveButton()
    {
        return this.moveButton as MoveCommand;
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

    private void DisableInput()
    {
        inputActions.Player.Movement.Disable();
        inputActions.Player.Aim.Disable();
        inputActions.Player.Dash.Disable();
        inputActions.Player.UseCard.Disable();
        inputActions.Player.NextCard.Disable();
        inputActions.Player.PrevCard.Disable();
        inputActions.Player.ChooseNewCard.Disable();
    }

}
