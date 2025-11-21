using Godot;
using System;

public partial class Bullet : RigidBody2D
{
	[Export]
	public int Speed {get; set;} = 100;
	

}
