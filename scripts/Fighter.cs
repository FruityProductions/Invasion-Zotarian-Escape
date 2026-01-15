using Godot;
using System;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;

public partial class Fighter : CharacterBody2D
{
	/*****************************Exports for interaction in Godot inspector **************************************/
	// Speed of the player (pixels/sec)
	[Export]
	public int Speed { get; set; } = 400;

	// Turret node, exported to be selectable in the client. Can be any weapon that inherits from type "Turret"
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
	public int DashCountMax { get; set; } = 2;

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
	//public AutoCannon AutoCannonFighterTurret { get; set; }
	//public MachineGun MachineGunFighterTurret { get; set; }
	//public LaserCannon LaserCannonFighterTurret { get; set; }
	//public Turret FighterTurret;
	
	
	//All weapons are type turret now, so _fighterTurret will encompass all weapons that inherit from type "Turret"
	//This will be the turret that is used in the PackedScene from above
	private Turret _fighterTurret;



	private bool _isDashing = false; //set dathing to false
	private float _dashTimeLeft = 0f;
	private Vector2 _dashDirection = Vector2.Zero; // Store the dash direction at (0,0)
	// Variable to prevent dashing during dash cooldown
	private bool _canDash = true;

	// Variable representing the amount of dashes left
	private int _dashCount = 2;

	// Variable to disable bullets until game is started, referenced here and in main
	public bool Started = false;
	private string _turretType;
	private TowerShip1 TowerShip;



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

		
		TowerShip = GetParent().GetNodeOrNull<TowerShip1>("TowerShip1");
		if(TowerShip == null)
		{
			GD.Print("TowerShip1 not found as a sibling of fighter.");
		}



		/********************* Turret Instantiation **********************/

		if(TurretScene == null)
		{
			GD.PrintErr("Error: Turret scene not assigned in the inspector");
		}
		else
		{
			//Set _fighterTurret to the PackedScene
			_fighterTurret = TurretScene.Instantiate<Turret>();
			//TurretSpawnPoint is Marker2D and is where the turret will spawn
			_fighterTurret.Position = turretSpawnPoint.Position;
			//Add to scene
			AddChild(_fighterTurret);
			
		}
		//// Using the resource loader to load the packed scene into the game
		//var TurretInstance = ResourceLoader.Load<PackedScene>(TurretScene.ResourcePath).Instantiate();
//
		//_turretType = TurretInstance.GetType().ToString();
		//if (_turretType == "AutoCannon")
		//{
			//AutoCannonFighterTurret = TurretInstance as AutoCannon;
			//AutoCannonFighterTurret.Position = turretSpawnPoint.Position;
			//AddChild(AutoCannonFighterTurret);
			//GD.Print(_turretType);
//
			////FighterTurret = TurretInstance as AutoCannon;
			////GD.Print("Turret type is: " + FighterTurret.GetType().ToString());
		//}
		//else if (_turretType == "LaserCannon")
		//{
			//LaserCannonFighterTurret = TurretInstance as LaserCannon;
			//LaserCannonFighterTurret.Position = turretSpawnPoint.Position;
			//AddChild(LaserCannonFighterTurret);
//
		//}
		//else if (_turretType == "MachineGun")
		//{
			//MachineGunFighterTurret = TurretInstance as MachineGun;
			//MachineGunFighterTurret.Position = turretSpawnPoint.Position;
			//AddChild(MachineGunFighterTurret);
		//}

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
		//Hide();
		//GetTree().CallGroup("ProjectilesParent", "Hide");
	}
	#endregion
	#region Process
	/* ***************************************** Process ***********************************************************/
	public override void _Process(double delta)
	{
	
		/**************************** Turret Aiming ************************************/
		// setting the vector of the mouse position vairable to the global mouse position method from godot
		Vector2 mousePosition = GetGlobalMousePosition();

		if (_fighterTurret != null)
		{
			Vector2 dir = (mousePosition - _fighterTurret.GlobalPosition).Normalized();
			_fighterTurret.Rotation = dir.Angle();
		}



		//**/********************************* Dash Timer **********************************/
		if (_isDashing)
		{
			//subtract a constant amount for dash timer
			_dashTimeLeft -= (float)delta;

			if (_dashTimeLeft <= 0)
			{
				EndDash();
			}
		}
		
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

		float moveSpeed = _isDashing ? DashSpeed : Speed;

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
			if(_fighterTurret is LaserCannonFighter laserTurret)
			{
				Vector2 mousePos = GetGlobalMousePosition();
				laserTurret.ShootAt(mousePos);
			}
			else
			{
				// Turret was previously assigned earlier in the process method
				_fighterTurret.Shoot();
			}

		}
	}
	#endregion

	#region Input
	/************************************************ Input ********************************************/

	public override void _Input(InputEvent @event)
	{
		// Checking the input, making sure the dash isn't cooling down, and making sure there are dashes available still.
		if (@event.IsActionPressed("Dash") && _canDash == true && _dashCount > 0)
		{
			StartDash();
			DashCooldown();
		}
	}
	#endregion
	#region Functions
	/************************************************Functions********************************************/
	private void StartDash()
	{
		// set dashing variable to true
		_isDashing = true;

		// fix collision
		// Disabling the collision mask on layer 1 (the one that interacts with the tower)
		SetCollisionMaskValue(1, false);

		// Enabling the collision mask on layer 5 (the layer that enemies exist on. This allows for dash to do damage)
		SetCollisionMaskValue(2, true);

		// subtract one dash
		_dashCount -= 1;

		// Assign timer
		_dashTimeLeft = DashTime;

		// Print statement for debugging
		//GD.Print("Dash Started");
	}
	private void EndDash()
	{
		// set dashing variable to false
		_isDashing = false;

		// fix collision

		// Disabling the collision mask on layer 5 (the layer that enemies exist on)
		SetCollisionMaskValue(2, false);

		// Enabling the collision mask on layer 1 (the one that interacts with the tower)
		SetCollisionMaskValue(1, true);

		// finish timer
		_dashTimeLeft = 0f;

		// Print statement for debugging
		//GD.Print("Dash Ended");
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
	public async void DashCooldown()
	{
		_canDash = false;
		await ToSignal(GetTree().CreateTimer(DashCooldownTime + DashTime), SceneTreeTimer.SignalName.Timeout);
		// Add a dash after cooldown happens
		_dashCount += 1;

		// Set dash count to max if too many dashes
		if (_dashCount > DashCountMax)
		{
			_dashCount = DashCountMax;
		}

		_canDash = true;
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
	#endregion
}
