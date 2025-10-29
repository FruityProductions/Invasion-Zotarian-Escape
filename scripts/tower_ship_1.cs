using Godot;
using System;

public partial class tower_ship_1 : Area2D
{
	[Export] public int MaxHealth = 200; // towers usually have more health
	private int currentHealth;

	public override void _Ready()
	{
		currentHealth = MaxHealth;

		// Connect signal if not connected in the editor
		this.BodyEntered += _on_body_entered;
	}

	private void _on_body_entered(Node2D body)
	{
		GD.Print("Collision detected with: " + body.Name);
		if (body.IsInGroup("Enemies"))
			TakeDamage(10);
	}

	public void TakeDamage(int amount)
	{
		currentHealth -= amount;
		if (currentHealth <= 0)
		{
			currentHealth = 0;
			Die();
		}
		else
		{
			GD.Print("Tower hit: Current health: " + currentHealth);
		}
	}

	private void Die()
	{
		GD.Print("Tower destroyed!");
		QueueFree(); // remove tower if destroyed (optional)
	}
}
