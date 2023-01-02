using System;
using UnityEngine;

[Serializable]
public struct GameUI
{
    public String name;

    public UIType type;
    public UIPage page;

    public bool activateOnStart;
}
