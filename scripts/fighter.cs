using Godot;
using System;
using System.Threading.Tasks;

public partial class Fighter : CharacterBody2D
{
	/* Adding a fire rate and fire timer can help implement auto fire when left mouse button is held. */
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

	[Export]
	public float FireRate {get; set;} = 0.2f;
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

	private bool CanFire = true;
	
	

	/**********************************Signals***********************************************/
	// Hit signal incase we want to use HP for the craft
	[Signal]
	public delegate void HitEventHandler();
	

	/***************************************Override funcitons************************************************/
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size; // Determining the screen size

		GetNode<AudioListener2D>("AudioListener2D").MakeCurrent();		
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
	
	/* event.IsActionReleased can help the shooting stop when mouse button is released. This will make dash more responsive
	because we will not be inside of the firing loop when dash is clickes.*/
	// Looking for an input that matches the godot project settings input mapping
	public override async void _Input(InputEvent @event)
	{
		// If the shoot action is pressed, call ShootBullet funciton
		if (@event.IsActionPressed("Shoot") && CanFire == true)
		{
			do
			{
				//GD.Print("Shoot Registered");
				ShootBullet(ProjectileScene);
				CanFire = false;
				// Making a timer, using the fire-rate variable to set the time it takes to time out, then fires again.
				await ToSignal(GetTree().CreateTimer(FireRate), SceneTreeTimer.SignalName.Timeout);
				GD.Print("Timer create method hit");
				CanFire = true;
			} while (@event.IsActionPressed("Shoot") == true);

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
	// Firerate timer timeout function
	public void OnFireRateTimerTimeout()
	{
		ShootBullet(ProjectileScene);
	}



	// funciton to shoot a projectile, can be any type of scene passed into the method that is of type bullet
	public void ShootBullet(PackedScene projectileToShoot)
	{
		// This instantiate creates an instance of a bullet object that is defined as it's created
		Bullet projectileInstance = projectileToShoot.Instantiate<Bullet>();
		
		// Adding the projectile to shoot to the parent group of projecetiles
		_projectilesParent.AddChild(projectileInstance);
		
		//The bullet was pushing the ship so bullet needs spawned outside of fighter's body
		//Spawn bullet in front of teh ship (offset in pixels)
		float spawnOffset = 50f;
		
		// Projectile Starts at the global position of the turret
		projectileInstance.GlobalPosition = GlobalPosition + (_aimDirection * spawnOffset);

		projectileInstance.Rotation = Rotation;

		// launch vector with the force of the launch
		Vector2 launchVector = _aimDirection * LaunchPower;

		// applying the force with the vector to the projectile
		projectileInstance.ApplyForce(launchVector);
	}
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
