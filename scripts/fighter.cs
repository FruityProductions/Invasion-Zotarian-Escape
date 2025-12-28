using Godot;
using System;
using System.Threading.Tasks;

public partial class Fighter : CharacterBody2D
{
	/*****************************Exports for interaction in Godot inspector **************************************/
	// Speed of the player (pixels/sec)
	[Export]
	public int Speed {get; set;} = 400; 
	
	// Turret node, exported to be selectable in the client
	[Export]
	public PackedScene TurretScene {get; private set;}
	
	// String name shoot action to be called from project settings.
	[Export]
	public string ShootAction {get; private set;} = "Shoot";
	
	// String name of group for projectiles
	[Export]
	public StringName ProjectilesParentGroup {get; private set;} = "ProjectilesParent";
	
	//Dash variables are float to use fractions of seconds for precision
	//DashTime controls duration of the dash action 
	[Export]
	public float DashTime { get; set; } = 1;
	
	//DashSpeed controls the speed of the dash
	[Export]
	public float DashSpeed { get; set; } =  1200f;
	
	// Explosion scene
	[Export] 
	public PackedScene ExplosionScene;

	[Export]
	public float FireRate {get; set;} = 0.2f;
	
	/*************************************Variable Declarations ****************************************/
	// projectile group variable
	
	public Vector2 ScreenSize; // size of the game window 
	public StringName TowerShipGroup { get; private set; } = "TowerShipGroup";
	public Turret FighterTurret {get; set;}
	private bool _isDashing = false; //set dathing to false
	private float _dashTimeLeft = 0f;
	private Vector2 _dashDirection = Vector2.Zero; // Store the dash direction at (0,0)
	
	// Variable to disable bullets until game is started, referenced here and in main
	public bool Started = false;
	

	/**********************************Signals***********************************************/
	// Hit signal incase we want to use HP for the craft
	[Signal]
	public delegate void HitEventHandler();
	

	/***************************************Override funcitons************************************************/
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size; // Determining the screen size

		GetNode<AudioListener2D>("AudioListener2D").MakeCurrent();

		// Get the turret spawn point
		Marker2D turretSpawnPoint = GetNode<Marker2D>("TurretSpawn");
		
		// Instantiating the temporary Scene
		var temp = TurretScene.Instantiate();

		// Conversion IF statement to allow for different turret placements while preserving aiming in the fighter script
		// Checking the type of the instantiated scene and converting it to a string
		if (temp.GetType().ToString() == "AutoCannon")
		{
			FighterTurret = TurretScene.Instantiate<AutoCannon>();
		}

		else if (temp.GetType().ToString() == "MachineGun")
		{
			FighterTurret = TurretScene.Instantiate<MachineGun>();
		}

		AddChild(FighterTurret);

		// Turret position is the marker position
		FighterTurret.Position = turretSpawnPoint.Position;
		
		// Here so the player is hidden at the beginning of the game
		// Player is revealed when Start() function is accessed below
		Hide();
		GetTree().CallGroup("ProjectilesParent", "Hide");

		// Checking to see if the projectiles parent variable is null. If so, let the user know that the group is null
	}
	
	/* event.IsActionReleased can help the shooting stop when mouse button is released. This will make dash more responsive
	because we will not be inside of the firing loop when dash is clickes.*/
	// Looking for an input that matches the godot project settings input mapping
	public override void _Input(InputEvent @event)
	{
		// Check for right mouse button click to trigger dash
		if (@event.IsActionPressed("Dash"))
		{
			StartDash();
		}

		if (@event.IsActionPressed("Shoot") && Started == true)
		{
			FighterTurret.Shoot();
		}
	}
		
	public override void _Process(double delta)
	{

		/**************************** Turret Aiming ************************************/
		// setting the vector of the mouse position vairable to the global mouse position method from godot
		Vector2 mousePosition = GetGlobalMousePosition();

		// the turret rotation is equal to the angle of where the mouse position is
		FighterTurret.Rotation = GetAngleTo(mousePosition);

		
		//**/*********************************Dash Timer **********************************/
		if(_isDashing)
		{
			//subtract a constant amount for dash timer
			_dashTimeLeft -= (float)delta;
			
			if(_dashTimeLeft <= 0)
			{
				EndDash();
			}
		}
		
		/***********************************Movement***********************************/
		Vector2 inputDir = Vector2.Zero;

		if (Input.IsActionPressed("MoveRight")) inputDir.X += 1;
		if (Input.IsActionPressed("MoveLeft"))  inputDir.X -= 1;
		if (Input.IsActionPressed("MoveDown"))  inputDir.Y += 1;
		if (Input.IsActionPressed("MoveUp"))    inputDir.Y -= 1;

		if (inputDir.Length() > 0)
		{
			inputDir = inputDir.Normalized();
		}

		float moveSpeed = _isDashing ? 1200f : Speed;

		Velocity = inputDir * moveSpeed;

		Rotation = inputDir.Angle();
		
		if (inputDir.Length() > 0)
		{
			inputDir = inputDir.Normalized();
			
			// Rotate ship to face movement direction
			// inputDir.Angle() is 90 degrees off. Godot uses radians. 180 degrees = 3.14 radians. The angle is 90 degrees off so add Pi / 2 to compensate for angle
			Rotation = inputDir.Angle() + Mathf.Pi / 2;
		}
		//CollisionShape2D uses MoveAndSlide();
		MoveAndSlide();


		Position = new Vector2(
			x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
			y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
		);
	}



	/************************************************Functions********************************************/

	private void StartDash()
	{
		_isDashing = true;
		CollisionLayer = 0;
		CollisionMask = 0;
		_dashTimeLeft = DashTime;
		GD.Print("Dash Started");
	}
	private void EndDash()
	{
		_isDashing = false;
		CollisionLayer = 1;
		CollisionMask = 2;
		_dashTimeLeft = 0f;
		GD.Print("Dash Ended");
	}

	private void OnDashHitboxAreaEntered(Area2D area)
	{
		if(!_isDashing) return;
		if(_isDashing && area.IsInGroup("Enemies"))
		{
			GD.Print("Enemy destroyed by Dash");
			SpawnExplosion();
			//remove the area2D from scene
			area.QueueFree();
		}
	}
	//Check if fighter is overlapping with the tower ship

	public void Start(Vector2 position)
	{
		// Reveals the player when the game is started
		Started = true;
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
