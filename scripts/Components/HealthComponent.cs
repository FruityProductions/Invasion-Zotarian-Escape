using Godot;
using System;

public partial class HealthComponent : Node2D
{
	[Export]
	float MaxHealth;
	private float _health;

	public override void _Ready()
	{
		_health = MaxHealth;
	}

	// Damage function to calculate damage taken from an attack
	/*
	public void Damage(Attack attack)
	{
		_health -= attack.AttackDamage;

		if (_health <= 0)
		{
			// This is the death logic
			GetParent().QueueFree();
		}
	}
	*/
}
