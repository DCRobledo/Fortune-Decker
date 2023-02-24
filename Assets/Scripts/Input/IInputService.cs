using UnityEngine;

public interface IInputService
{
    public void OnEnableInput();
    public void OnDisableInput();

    public void TogglePlayerInput(bool setActive);
    public void ToggleUIInput(bool setActive);

    public Vector2 GetMovingDirection();
    public Vector2 GetAimDirection();
    
    public InputActions GetInputActions();
    public MoveCommand GetMoveButton();
}