using UnityEngine;

public class PlayerGraphics : EntityGraphics
{
    private IInputService inputService;

    private void Start() 
    {
        inputService = ServiceLocator.instance.GetService<IInputService>();
    }

    private void Update() 
    {
        SetMovingAnimation(inputService.GetMovingDirection());
    }
}
