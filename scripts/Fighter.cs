using Godot;
using System;
using System.Reflection.PortableExecutable;
using System.Threading;
using System.Threading.Tasks;

public partial class Fighter : CharacterBody2D
{
	/*****************************Exports for interaction in Godot inspector **************************************/
	// Speed of the player (pixels/sec)
	[Export]
	public int Speed { get; set; } = 400;

	// Turret node, exported to be selectable in the client
	[Export]
	public PackedScene TurretScene { get; set; }

	// String name shoot action to be called from project settings.
	[Export]
	public string ShootAction { get; private set; } = "Shoot";

	// String name of group for projectiles
	[Export]
	public StringName ProjectilesParentGroup { get; private set; } = "ProjectilesParent";

	//Dash variables are float to use fractions of seconds for precision
	//DashTime controls duration of the dash action 
	[Export]
	public float DashTime { get; set; } = 0.25f;

	//DashSpeed controls the speed of the dash
	[Export]
	public float DashSpeed { get; set; } = 1200f;

	// Amount of Dashes available before cooldown
	public int DashCountMax { get; set; } = 3;

	// Dash Cooldown for game balance
	[Export]
	public double DashCooldownTime { get; set; } = 0.25;

	// Explosion scene
	[Export]
	public PackedScene ExplosionScene;

	[Export]
	public float FireRate { get; set; } = 0.2f;

	/*************************************Variable Declarations ****************************************/
	// projectile group variable

	public Vector2 ScreenSize; // size of the game window 
	public StringName TowerShipGroup { get; private set; } = "TowerShipGroup";
	public AutoCannon AutoCannonFighterTurret { get; set; }
	public MachineGun MachineGunFighterTurret { get; set; }
	public LaserCannon LaserCannonFighterTurret { get; set; }
	//public Turret FighterTurret;



	public bool _isDashing {get; set;}= false; //set dathing to false
	private float _dashTimeLeft = 0f;
	private Vector2 _dashDirection = Vector2.Zero; // Store the dash direction at (0,0)
	// Variable to prevent dashing during dash cooldown
	private bool _canDash = true;

	// Variable representing the amount of dashes left
	private int _dashCount = 2;

	// Variable to disable bullets until game is started, referenced here and in main
	public bool Started = false;
	private string _turretType;

	// boolean variable for dash smootheness
	private bool _timerStarted = false;


	/**********************************Signals***********************************************/
	// Hit signal incase we want to use HP for the craft
	[Signal]
	public delegate void HitEventHandler();


	/***************************************Override funcitons************************************************/

	#region Ready
	/*************************************** Ready ************************************************/
	public override void _Ready()
	{
		// Determining the screen size
		ScreenSize = GetViewportRect().Size;

		//GetNode<AudioListener2D>("AudioListener2D").MakeCurrent();

		// Get the turret spawn point
		Marker2D turretSpawnPoint = GetNode<Marker2D>("TurretSpawn");





		/********************* Turret Instantiation **********************/


		// Using the resource loader to load the packed scene into the game
		var TurretInstance = ResourceLoader.Load<PackedScene>(TurretScene.ResourcePath).Instantiate();

		_turretType = TurretInstance.GetType().ToString();
		if (_turretType == "AutoCannon")
		{
			AutoCannonFighterTurret = TurretInstance as AutoCannon;
			AutoCannonFighterTurret.Position = turretSpawnPoint.Position;
			AddChild(AutoCannonFighterTurret);
			GD.Print(_turretType);

			//FighterTurret = TurretInstance as AutoCannon;
			//GD.Print("Turret type is: " + FighterTurret.GetType().ToString());
		}
		else if (_turretType == "LaserCannon")
		{
			LaserCannonFighterTurret = TurretInstance as LaserCannon;
			LaserCannonFighterTurret.Position = turretSpawnPoint.Position;
			AddChild(LaserCannonFighterTurret);

		}
		else if (_turretType == "MachineGun")
		{
			MachineGunFighterTurret = TurretInstance as MachineGun;
			MachineGunFighterTurret.Position = turretSpawnPoint.Position;
			AddChild(MachineGunFighterTurret);
		}

		// Debugging to see what type the scene is
		//GD.Print("Turret type is: " + FighterTurret.GetType().ToString());

		// Conversion IF statement to allow for different turret placements while preserving aiming in the fighter script
		// Checking the type of the instantiated scene and converting it to a string


		//FighterTurret = TurretScene.Instantiate<AutoCannon>();


		// if (FighterTurret != null)
		// {
		// 	// Turret position is the marker position
		// 	AddChild(FighterTurret);
		// }

		//FighterTurret.Position = turretSpawnPoint.Position;

		// Here so the player is hidden at the beginning of the game
		// Player is revealed when Start() function is accessed below
		Hide();
		GetTree().CallGroup("ProjectilesParent", "Hide");
	}
	#endregion
	#region Process
	/* ***************************************** Process ***********************************************************/
	public override void _Process(double delta)
	{
	
		/**************************** Turret Aiming ************************************/
		// setting the vector of the mouse position vairable to the global mouse position method from godot
		Vector2 mousePosition = GetGlobalMousePosition();

		// Getting the turret that was Instantiated during _Ready
		var turret = GetTurret();

		// the turret rotation is equal to the angle of where the mouse position is
		turret.Rotation = GetAngleTo(mousePosition);
		
		/*********************************** Process Inputs ***********************************/

		/************************ Movement + Dash *************************/

		Vector2 inputDir = Vector2.Zero;

		if (Input.IsActionPressed("MoveRight")) inputDir.X += 1;
		if (Input.IsActionPressed("MoveLeft")) inputDir.X -= 1;
		if (Input.IsActionPressed("MoveDown")) inputDir.Y += 1;
		if (Input.IsActionPressed("MoveUp")) inputDir.Y -= 1;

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


		/************************ Shooting *************************/

		if (Input.IsActionPressed("Shoot") && Started == true)
		{
			// Turret was previously assigned earlier in the process method
			turret.Shoot();
		}
	}
	#endregion

	#region Input
	/************************************************ Input ********************************************/

	public override void _Input(InputEvent @event)
	{
		// Checking the input, making sure the dash isn't cooling down, and making sure there are dashes available still.
		if (@event.IsActionPressed("Dash") && _canDash == true)
		{
			StartDash();
		}
	}
	#endregion
	#region Functions
	/************************************************Functions********************************************/
	// Async function to allow for awaiting the timer timeout
	private async void StartDash()
	{

		// subtract one dash
		_dashCount -= 1;

		// if out of dash charges, can't start a dash until cooldown happens
		if (_dashCount == 0)
		{
		_canDash = false;
		}


		// set dashing variable to true
		_isDashing = true;

		// Try to grab the dash timer. If it's null, instantiate a new one
		Godot.Timer dashTimer = GetNode<Godot.Timer>("dashTimer");
		if (dashTimer == null)
		{
			dashTimer = new Godot.Timer();
			AddChild(dashTimer);			
		}

		// The dash time is equal to the set dash time plus any other dashes that have been performed
		dashTimer.WaitTime += DashTime;

		// if the timer isn't started, start the timer. If it is already, then we just add to the wait time.
		if (!_timerStarted)
		{
			// Start the timer
			dashTimer.Start();
			_timerStarted = true;

			// wait for the timer to timeout
			await ToSignal(dashTimer, "timeout");
			_timerStarted = false;
		}

		// if there are no dashes left when timeout occurs, remove the timer from the tree
		if (_dashCount == 0)
		{
			dashTimer.QueueFree();
		}

		// set dashing variable to false
		_isDashing = false;

		// If the player isn't actively dashing, wait for the dash to cooldown, and refresh all expended uses.
		if (!_isDashing)
		{
			// Create an anonymous timer and wait for it to timeout. Waiting for "DashCooldownTime" amount of seconds
			await ToSignal(GetTree().CreateTimer(DashCooldownTime), SceneTreeTimer.SignalName.Timeout);

			// Dash refresh
			_dashCount = DashCountMax;
		}
		_canDash = true;
	}

	private void OnDashHitboxAreaEntered(Area2D area)
	{
		if (!_isDashing) return;
		if (_isDashing && area.IsInGroup("Enemies"))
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


	// Dynamic method so we can return the correct turret object
	public dynamic GetTurret()
	{
		if (_turretType == "AutoCannon")
		{
			return AutoCannonFighterTurret;
		}
		if (_turretType == "LaserCannon")
		{
			return LaserCannonFighterTurret;
		}
		if (_turretType == "MachineGun")
		{
			return MachineGunFighterTurret;
		}
		else
		{
			return null;
		}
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
	#endregion
}
