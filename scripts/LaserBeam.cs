using Godot;
using System;
public partial class LaserBeam : Node2D
{
public override void _Ready()
	{
		AddToGroup("PlayerLasers");

		var sprite = GetNode<Sprite2D>("LaserSprite");

		sprite.Modulate = new Color(1, 0, 0);
		sprite.Centered = false; // <-- FIX
	}
}
