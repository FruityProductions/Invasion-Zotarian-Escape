using Godot;
using System;

public partial class Scrap : Area2D
{
    [Signal]
    public delegate void AddXPEventHandler();
    public void OnBodyEntered()
    {
        {
            Global.Instance.XPTotal += 1;
            Global.Instance.XPCurrent += 1;            
            QueueFree();
        }

    }
}
