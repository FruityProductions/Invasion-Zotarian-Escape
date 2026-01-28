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
	public double DashCooldownTime { get; set; } = 1;//1 seconds between dashes

	// Explosion scene
	[Export]
	public PackedScene ExplosionScene;

	[Export]
	public float FireRate { get; set; } = 0.2f;

	public float DashDamage {get; set;}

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
	private Area2D _dashHitBox;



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

		_dashHitBox = GetNode<Area2D>("DashHitbox");
		_dashHitBox.AreaEntered += OnDashHitboxAreaEntered;
   		//Do not monitor this hitbox unless dashing
   		_dashHitBox.Monitoring = false;	

		// setting dash damage equal to global dash damage
		DashDamage = Global.Instance.DashDamage;
		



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
			_fighterTurret.Rotation = GetAngleTo(mousePosition);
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
				laserTurret.Shoot();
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
		//Set _isDashing to true to monitor dash
		_isDashing = true;
		_dashCount -= 1;
		//set dash timer to dash time
		_dashTimeLeft = DashTime;


		// Turn off the player's colllision, allows player to move through tower ship
		SetCollisionMaskValue(3, false);
		SetCollisionMaskValue(1, false);
		SetCollisionLayerValue(2, false);



		//Monitor the dashHitbox when dashing
		_dashHitBox.Monitoring = true;
	}

	private void EndDash()
	{
		// Turn on the player's colllision, stops player from moving through tower ship
		SetCollisionMaskValue(3, true);
		SetCollisionMaskValue(1, true);
		SetCollisionLayerValue(2, true);

		//_set isDashing to false
		_isDashing = false;
		//Make sure timer is set back to 0;
		_dashTimeLeft = 0f;
		//Disable monitoring after dash is over
		_dashHitBox.Monitoring = false;
	}

	private void OnDashHitboxAreaEntered(Area2D area)
	{
		//GD.Print("OnDashHItboxAreaEntered called. ENEMY?: " + area);

		if (!_isDashing) return;
		if (area.IsInGroup("Enemies"))
		{
			// Update the damage in event of an upgrade
			DashDamage = Global.Instance.DashDamage;
			var enemy = area.GetNode<Enemy>(".");
			//GD.Print("Health Before Damage: " + enemy._health);
			SpawnExplosion();
			enemy.TakeDamage(DashDamage);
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
