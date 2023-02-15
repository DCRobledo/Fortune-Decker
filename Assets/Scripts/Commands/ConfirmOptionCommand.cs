using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfirmOptionCommand : Command
{
    public override void Execute() 
    {
        LevelUpUI.instance.ConfirmSelectedButton();
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
