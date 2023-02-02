using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseCardCommand : Command
{
    private PlayerSkills playerSkills;

    public UseCardCommand(PlayerSkills playerSkills)
    {
        this.playerSkills = playerSkills;
    }

    public override void Execute() 
    {
        playerSkills.UseCard();
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
