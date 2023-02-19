using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseCardCommand : Command
{
    private PlayerSkills playerSkills;

    public UseCardCommand()
    {
        this.playerSkills = PlayerController.instance.GetPlayerComponent<PlayerSkills>();
    }

    public override void Execute() 
    {
        playerSkills.UseCard();
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
