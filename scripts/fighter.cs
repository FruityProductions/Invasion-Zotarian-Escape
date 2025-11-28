using Godot;
using System;

public partial class Fighter : Area2D
{
	
	/*****************************Exports for interaction in Godot inspector **************************************/
	// Speed of the player (pixels/sec)
	[Export]
	public int Speed {get; set;} = 400; 
	
	// Turret node, exported to be selectable in the client
	[Export]
	public Node2D Turret {get; private set;}

	// Packed Projectile scene variable selectable from client
	[Export]
	public PackedScene ProjectileScene {get; private set;}
	
	// String name shoot action to be called from project settings.
	[Export]
	public string ShootAction {get; private set;} = "Shoot";
	
	// String name of group for projectiles
	[Export]
	public StringName ProjectilesParentGroup {get; private set;} = "ProjectilesParent";
	
	// Launch power variable exported to godot client
	[Export]
	public float LaunchPower {get; set; } = 40000f;
	/*************************************Variable Declarations ****************************************/
	// projectile group variable
	private Node _projectilesParent;

	// Angle vector for where bullet will go. Mimics turret
	private Vector2 _aimDirection;
	
	public Vector2 ScreenSize; // size of the game window
	

	/**********************************Signals***********************************************/
	// Hit signal incase we want to use HP for the craft
	[Signal]
	public delegate void HitEventHandler();
	

	/***************************************Override funcitons************************************************/
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size; // Determining the screen size
		
		// selecting all projectiles into one parent variable
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);
		
		// Checking to see if the projectiles parent variable is null. If so, let the user know that the group is null
		if (_projectilesParent == null)
		{
			GD.PushWarning("No projectiles parent found in projectiles group" + ProjectilesParentGroup);
		}
	}
	
	// Looking for an input that matches the godot project settings input mapping
	public override void _Input(InputEvent @event)
	{
		// If the shoot action is pressed, call ShootBullet funciton
		if (@event.IsActionPressed("Shoot"))
		{
			//GD.Print("Shoot Registered");d
			ShootBullet(ProjectileScene);
		}
	}
		
	public override void _Process(double delta)
	{
		/**************************** Aiming ************************************/
		
		// setting the vector of the mouse position vairable to the global mouse position method from godot
		Vector2 mousePosition = GetGlobalMousePosition();
		
		// the turret rotation is equal to the angle of where the mouse position is
		Turret.Rotation = GetAngleTo(mousePosition);		
		
		// the aim direciton for the bullet
		_aimDirection = GlobalPosition.DirectionTo(mousePosition);
		
		/***********************************Movement***********************************/
		var velocity = Vector2.Zero; // The fighter's movement vector.

		if (Input.IsActionPressed("MoveRight"))
		{
			velocity.X += 100;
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



	/************************************************Functions********************************************/
	// funciton to shoot a projectile, can be any type of scene passed into the method that is of type bullet
	public void ShootBullet(PackedScene projectileToShoot)
	{
		// This instantiate creates an instance of a bullet object that is defined as it's created
		Bullet projectileInstance = projectileToShoot.Instantiate<Bullet>();
		
		// Adding the projectile to shoot to the parent group of projecetiles
		_projectilesParent.AddChild(projectileInstance);
		
		// Projectile Starts at the global position of the turret
		projectileInstance.GlobalPosition = GlobalPosition;

		// launch vector with the force of the launch
		Vector2 launchVector = _aimDirection * LaunchPower;

		// applying the force with the vector to the projectile
		projectileInstance.ApplyForce(launchVector);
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
