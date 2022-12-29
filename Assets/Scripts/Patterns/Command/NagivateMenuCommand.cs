using System;
using System.Collections.Generic;
using UnityEngine;

public class NagivateMenuCommand : Command
{
    public override void Execute() { throw new System.NotImplementedException(); }

    public override void ExecuteWithParameters(params object[] parameters) 
    {
        LevelUpUI.instance.NavigateOptions((Vector2) parameters[0]);
    }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
