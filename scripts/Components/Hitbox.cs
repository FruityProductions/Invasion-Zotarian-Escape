using Godot;
using System;

public partial class Hitbox : Area2D
{
	
	[Export]
	public Health healthComponent {get; set;}

	// IMPORTANT TO NOT ATTACH ANY OTHER NODES TO A HITBOX, Will crash the game

	/*
	//Damage takes an attack variable
	public void Damage(Attack attack)
	{
		if (healthComponent != null)
		{
			//if a health component is attached to this node, then damage that component.
			healthComponent.Damage(attack)
		}
	}
	*/
}
