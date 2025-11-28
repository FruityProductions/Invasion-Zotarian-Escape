using Godot;
using System;

public partial class TowerShip1 : StaticBody2D
{
	[Export] public int MaxHealth = 500; // towers usually have more health
	[Export] public int SpiderDamage { get; set; } = 10;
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

		// ❌ Removed: StaticBody2D cannot have BodyEntered
		// this.BodyEntered += _on_body_entered;
	}

	// You can still keep this method for debugging if you call it manually from spiders
	private void _on_body_entered(Node2D body)
	{
		GD.Print("Collision detected with: " + body.Name);
		if(body.IsInGroup("Enemies"))
		{
			GD.Print(body.Name + " disappeared!");
			currentHealth -= SpiderDamage;
			
			if(currentHealth < 0)
				currentHealth = 0;
			
			if(healthBar != null)
				healthBar.Value = currentHealth;
			
			body.QueueFree();
		}
	}

	public void TakeDamage(int amount)
	{
		currentHealth -= amount;
		if (currentHealth <= 0)
		{
			currentHealth = 0;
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
		QueueFree(); 
	}
}
