using Godot;
using System;

public partial class Hitbox : Area2D
{
	// As it currently stands, this is simply a template to add to any enemies. 
	// When it is attached to enemies that already have collision, it becomes quite the jumble.
	[Export]
	public Health healthComponent {get; set;}

	// IMPORTANT TO NOT EXPORT ANY OTHER NODES IN HITBOX AS THE HEALTHCOMPONENT, Will crash the game

	//Damage takes an attack variable
	public void Damage(Attack attack)
	{
		if (healthComponent != null)
		{
			//if a health component is attached to this node, then damage that component.
			healthComponent.Damage(attack);
		}
	}
	
}
