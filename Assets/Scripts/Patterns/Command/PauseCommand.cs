using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseCommand : Command
{
    public override void Execute() 
    {
        GameController.instance.Pause(true);
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
