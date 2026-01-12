using Godot;
using System;

public partial class Attack : Node
{
    [Export]
    public float AttackDamage {get; set;}
    [Export]
    public Vector2 AttackPosition;

}