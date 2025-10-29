using Godot;
using System;

public partial class fighter : Area2D
{
	[Export] public int MaxHealth = 100;
	
	private int currentHealth;
	
	public float Speed = 200.0f;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		currentHealth = MaxHealth;
		////Connect signal if not connected in editor
		//this.BodyEntered += _on_body_entered;
	}
	private void _on_body_entered(Node2D body){
		GD.Print("Collision detected with: " + body.Name);
		if(body.IsInGroup("Enemies"))
		TakeDamage(10);
	}
	
	public void TakeDamage(int amount){
		currentHealth -= amount;
		if(currentHealth <= 0){
			currentHealth = 0; 
			Die();
		}
		else{
			GD.Print("Ship hit: Current health: " + currentHealth);
		}
	}
	private void Die(){
		GD.Print("Ship destroyed!");
		QueueFree();//remove the ship from the scene
	}

}
	
