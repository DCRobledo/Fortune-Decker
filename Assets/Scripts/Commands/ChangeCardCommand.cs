using System;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCardCommand : Command
{
    public override void Execute() { throw new System.NotImplementedException(); }

    public override void ExecuteWithParameters(params object[] parameters) 
    {
        CardController.instance.ChangeActiveCard(Convert.ToInt32(parameters[0]) >= 0);
    }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
