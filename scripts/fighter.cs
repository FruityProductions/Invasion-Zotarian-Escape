using Godot;
using System;

public partial class Fighter : Area2D
{
	
	// Speed of the player (pixels/sec)
	[Export]
	public int Speed {get; set;} = 400; 
	public Vector2 ScreenSize; // size of the game window
	
	// Hit signal incase we want to use HP for the craft
	[Signal]
	public delegate void HitEventHandler();
	
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size; // Determining the screen size
	}
	
	public override void _Process(double delta)
	{
		
		// Movement input detection
		var velocity = Vector2.Zero; // The fighter's movement vector.
		
		if (Input.IsActionPressed("MoveRight"))
		{
			velocity.X += 1;
		}
		
		if (Input.IsActionPressed("MoveLeft"))
		{
			velocity.X -= 1;
		}
		
		if (Input.IsActionPressed("MoveDown"))
		{
			velocity.Y += 1;
		}
		
		if (Input.IsActionPressed("MoveUp"))
		{
			velocity.Y -= 1;
		}
		
		// var sprite = GetNode<Sprite2D>("Sprite2D");
		
		// Normalizing the velocity so diagonals aren't faster
		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
		}
		
		// Preventing the fighter from going off screen
		Position += velocity * (float)delta;
		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
		
		
	}
}





	// Old code previously built for the player
	/*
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
	*/
