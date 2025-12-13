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
	//Dash variables are float to use fractions of seconds for precision
	//DashTime controls duration of the dash action 
	[Export]
	public float DashTime { get; set; } = .3f;
	
	//DashSpeed controls the speed of the dash
	[Export]
	public float DashSpeed { get; set; } =  1200f;
	
	// Explosion scene
	[Export] 
	public PackedScene ExplosionScene;
	public StringName TowerShipGroup { get; private set; } = "TowerShipGroup";

	
	/*************************************Variable Declarations ****************************************/
	// projectile group variable
	private Node _projectilesParent;

	// Angle vector for where bullet will go. Mimics turret
	private Vector2 _aimDirection;
	
	public Vector2 ScreenSize; // size of the game window
	
	private bool _isDashing = false; //set dathing to false
	private float _dashTimeLeft = 0f;
	private Vector2 _dashDirection = Vector2.Zero; // Store the dash direction at (0,0)
	
	

	/**********************************Signals***********************************************/
	// Hit signal incase we want to use HP for the craft
	[Signal]
	public delegate void HitEventHandler();
	

	/***************************************Override funcitons************************************************/
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size; // Determining the screen size
		
		// Here so the player is hidden at the beginning of the game
		Hide();
		GetTree().CallGroup("ProjectilesParent", "Hide");
		// Player is revealed when Start() function is accessed below

		// selecting all projectiles into one parent variable
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);
		
		// Checking to see if the projectiles parent variable is null. If so, let the user know that the group is null
		if (_projectilesParent == null)
		{
			GD.PushWarning("No projectiles parent found in projectiles group " + ProjectilesParentGroup);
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
				// Check for right mouse button click to trigger dash
		if (@event.IsActionPressed("Dash"))
		{
			StartDash();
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
		//**/*********************************Dash Timer **********************************/
		if(_isDashing)
		{
			_dashTimeLeft -= (float)delta;
			
			if(_dashTimeLeft <= 0)
			{
				EndDash();
			}
		}
		
		/***********************************Movement***********************************/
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
				
		// Normalizing the velocity so diagonals aren't faster
		if (velocity.Length() > 0)
		{
			//toggle between dash speed or normal speed
			velocity = velocity.Normalized() * (_isDashing ? DashSpeed : Speed);
		}
		//Save current position, so if area is inside of ship we can return to previous position. 
		//This will prevent overlap with ship
		Vector2 previousPosition = Position;
		
		// Preventing the fighter from going off screen
		Position += velocity * (float)delta;
		
		//If not dashing AND touching tower. Stay at previous position instead of overlapping with TowerShip
		//IsTouchingTower returns bool
		if(!_isDashing && IsTouchingTower())
		{
			Position = previousPosition;
		}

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
	private void StartDash()
	{
		_isDashing = true;
		_dashTimeLeft = DashTime;
		GD.Print("Dash Started");
	}
	private void EndDash()
	{
		_isDashing = false;
		_dashTimeLeft = 0f;
		GD.Print("Dash Ended");
		
		if(IsTouchingTower())
		{
			PushOutOfTower();
		}
	}
// Push the fighter out of the tower collision area
	private void PushOutOfTower()
	{
		int pushDistance = 100; // How far to push each step
		//find center of screen to continue 
		Vector2 screenCenter = ScreenSize / 2;
		//subtract screenCenter from Position to set Vector direction
		Vector2 awayFromCenter = (Position - screenCenter).Normalized();
		Position += awayFromCenter * pushDistance;
		if (!IsTouchingTower())
		{
			GD.Print("Pushed out of tower (fallback method)");
			return;
		}
	}
	private void OnAreaEntered(Area2D area)
	{
		if(_isDashing && area.IsInGroup("Enemies"))
		{
			GD.Print("Enemy destroyed by Dash");
			SpawnExplosion();
			area.QueueFree();
		}
	}
	//Check if fighter is overlapping with the tower ship
	private bool IsTouchingTower()
	{
		//TowerShip is StaticBody so I will check for overlapping bodiew
		var overlappingBodies = GetOverlappingBodies();
		//For each active body in overlappingBodies, we will check if it is in group "TowerShipGroup"
		foreach (var body in overlappingBodies)
		{
			if (body.IsInGroup(TowerShipGroup))
			{
				return true;
			}
		}
		
		return false;

	}
	public void Start(Vector2 position)
	{
		// Reveals the player when the game is started
		Show();
		Position = position;
	}

	public void SpawnExplosion()
	{

		if (ExplosionScene == null)
		{
			GD.PrintErr("ERROR: ExplosionScene is not assigned in the inspector!");
			return;
		}

		Node2D explosion = ExplosionScene.Instantiate<Node2D>();
			
		explosion.GlobalPosition = GlobalPosition;
			
		GetTree().Root.AddChild(explosion);

	}
}
