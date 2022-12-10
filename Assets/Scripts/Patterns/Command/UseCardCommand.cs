using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseCardCommand : Command
{
    private PlayerActions playerActions;

    public UseCardCommand(PlayerActions playerActions)
    {
        this.playerActions = playerActions;
    }

    public override void Execute() 
    {
        playerActions.UseCard();
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
