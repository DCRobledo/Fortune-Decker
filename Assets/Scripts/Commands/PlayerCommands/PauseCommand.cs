using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseCommand : Command
{
    IPauseService pauseService;

    public PauseCommand()
    {
        pauseService = ServiceLocator.instance.GetService<IPauseService>();
    }

    public override void Execute() 
    {
        pauseService.Pause(true);
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
