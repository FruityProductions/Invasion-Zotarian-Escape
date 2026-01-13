using Godot;
using System;

public partial class Enemy : Area2D
{
    [Export]
    public float Health {get; set;}
}