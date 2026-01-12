using Godot;
using System;

public partial class Health : Node2D
{
	[Export]
	float MaxHealth;
	public float health;

	public override void _Ready()
	{
		health = MaxHealth;
	}

	//Damage function to calculate damage taken from an attack
	
	public void Damage(Attack attack)
	{
		health -= attack.AttackDamage;

		if (health <= 0)
		{
			// This is the death logic

			// In order to call the death method, we need to access it in the parent file at the moment
			GetParent().QueueFree();
		}
	}
	
}
