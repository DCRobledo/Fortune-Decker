using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseNewCardCommand : Command
{
    public override void Execute() 
    {
        if(HUD.instance.GetNumOfCardsToChoose() > 0)
        {
            UIController.instance.PushPage(UIType.LEVEL_UP);
        }
    }

    public override void ExecuteWithParameters(params object[] parameters) { throw new System.NotImplementedException(); }
    
    public override void Undo() { throw new System.NotImplementedException(); }
}
