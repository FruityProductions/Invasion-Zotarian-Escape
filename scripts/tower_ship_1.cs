using Godot;
using System;

public partial class tower_ship_1 : Area2D
{
	[Export] public int MaxHealth = 200; // towers usually have more health
	private int currentHealth;
	private ProgressBar healthBar; //reference to UI bar

	public override void _Ready()
	{
		currentHealth = MaxHealth;
		//Get the ProgressBar
		//The Bar is a child of this node. If Bar is moved, update the path to the correct node
		//Ex. If moved to the UI layer use: healthBar = GetNode<ProgressBar>("/root/Main/UI/health_bar");
		healthBar = GetNode<ProgressBar>("health_bar");
		
		UpdateHealthBar();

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
			//If current health is below 0, set it to 0.
			currentHealth = 0;
			//Update HealthBar to match currentHealth
			UpdateHealthBar();
			Die();
		}
		else
		{
			UpdateHealthBar();
			GD.Print("Tower hit: Current health: " + currentHealth);
		}
	}

	private void UpdateHealthBar()
	{
		if(healthBar != null)
		{
			healthBar.MaxValue = MaxHealth;
			healthBar.Value = currentHealth;
		}
	}
	private void Die()
	{
		GD.Print("Tower destroyed!");
		QueueFree(); // remove tower if destroyed (optional)
	}
}
