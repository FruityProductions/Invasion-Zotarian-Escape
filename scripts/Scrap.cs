using Godot;
using System;

public partial class Scrap : Area2D
{

    public void OnBodyEntered(Fighter body)
    {
        body.AddXP();
        QueueFree();
    }
}
