using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashCommand : Command
{
    private EntityMovement entityMovement;

    public DashCommand(EntityMovement entityMovement)
    {
        this.entityMovement = entityMovement;
    }

    public override void Execute() 
    {
        entityMovement.Dash();
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
