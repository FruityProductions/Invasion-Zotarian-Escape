using Godot;
using System;
using System.ComponentModel;

public partial class AutoCannon : Turret
{
	/************************************************ Variable Exports ***********************************/
	// Projectile Parent Group name 
	[Export]
	public StringName ProjectilesParentGroup { get; private set; } = "ProjectilesParent";

	// Packed Projectile scene variable selectable from client

	// Launch power variable exported to godot client
	[Export]
	public float LaunchPower { get; set; } = 40000f;

	// String name shoot action to be called from project settings.
	[Export]

	/**************************************************Private Variable Declaration*************************/

	public PackedScene ProjectileScene { get; set; } = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/AutoCannonBullet.tscn");

	// Private fields have _ leading their name GDScript naming convention
	private Vector2 _aimDirection;
	private Node _projectilesParent;
	private AudioStreamPlayer2D _fireSound;


	// private variable to prevent multiple shots while awaiting fireRateTimer
	private bool _canShoot = true;
	private bool _canBurst = true;
	private bool _isLeft = true;

	private double deadzone = 0.2;
	private double rotationSpeed = 5.0;
	private double targetAngle;

	/*************************************************** Ready ***********************************************/
	public override void _Ready()
	{
		_fireSound = GetNode<AudioStreamPlayer2D>("FireSound");
		_fireSound.PitchScale = 2.0f;
		// Assigning the first node in the tree that matches the group name to a variable
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);

		// Checking to see if projectile parent group is empty
		if (_projectilesParent == null) GD.PushWarning("No projectiles parent found in projectiles group " + ProjectilesParentGroup);

	}

	/************************************************Functions********************************************/
	// funciton to shoot a projectile, can be any type of scene passed into the method that is of type bullet
	// Using new keyword to hide the previous method
	async public override void Shoot()
	{
		// No burst fire
		if (!Global.Instance.AutoFighterBurstFire)
		{
			if (_canShoot == true)
			{
				_fireSound.Play();

				_canShoot = false;
				// This instantiate creates an instance of a bullet object that is defined as it's created
				Bullet projectileInstance = ProjectileScene.Instantiate<Bullet>();

				// Set the rotation of the bullet to the rotation of the turret, so that it points the correct direction
				//setting Rotation to GlobalRotation
				projectileInstance.Rotation = GlobalRotation;

				// Adding the projectile to shoot to the parent group of projecetiles
				GetTree().Root.AddChild(projectileInstance);


				/**************************************** Left/Right Shoot Action ****************************************/
				if (_isLeft == true)
				{
					projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint1").GlobalPosition;
					_isLeft = false;
				}
				else
				{
					projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint2").GlobalPosition;
					_isLeft = true;
				}

				// ****************************Mouse/Keyboard aiming*******************************
				// Getting the global mouse position for use in bullet Direction calculation
				if (!Global.Instance.Controller)
				{
					Vector2 mousePosition = GetGlobalMousePosition();

					// Getting the direction to the global mouse position for bullet direction
					_aimDirection = GlobalPosition.DirectionTo(mousePosition);
				}

				// ************************** Controller aiming ***********************************
				else
				{
					Vector2 inputVector = new Vector2(
						Input.GetJoyAxis(0, JoyAxis.RightX),
						Input.GetJoyAxis(0, JoyAxis.RightY)
					);


					if (inputVector.Length() >= deadzone)
					{
						targetAngle = inputVector.Angle();
					}

					float x = Mathf.Cos((float)targetAngle);
					// Sine of the angle gives the Y component
					float y = Mathf.Sin((float)targetAngle);

					_aimDirection = new Vector2(x, y);
				}
				// launch vector with the force of the launch
				Vector2 launchVector = _aimDirection * LaunchPower;

				// applying the force with the vector to the projectile
				projectileInstance.ApplyForce(launchVector);

				// This one line should create a timer and wait for it to time out. This allows for auto-shooting when method is called in _process.
				await ToSignal(GetTree().CreateTimer(Global.Instance.FireRateAutoFighter), SceneTreeTimer.SignalName.Timeout);

				_canShoot = true;
			}
		}
		// burst fire logic
		else
		{
			if (_canShoot == true)
			{
				_canShoot = false;
				// This instantiate creates an instance of a bullet object that is defined as it's created
				Bullet projectileInstance = ProjectileScene.Instantiate<Bullet>();

				// Set the rotation of the bullet to the rotation of the turret, so that it points the correct direction
				//setting Rotation to GlobalRotation
				projectileInstance.Rotation = GlobalRotation;

				// Adding the projectile to shoot to the parent group of projecetiles
				GetTree().Root.AddChild(projectileInstance);

				/**************************************** Left/Right Shoot Action ****************************************/
				if (_isLeft == true)
				{
					projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint1").GlobalPosition;
					_isLeft = false;
				}
				else
				{
					projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint2").GlobalPosition;
					_isLeft = true;
				}

				// ****************************Mouse/Keyboard aiming*******************************
				// Getting the global mouse position for use in bullet Direction calculation
				if (!Global.Instance.Controller)
				{
					Vector2 mousePosition = GetGlobalMousePosition();

					// Getting the direction to the global mouse position for bullet direction
					_aimDirection = GlobalPosition.DirectionTo(mousePosition);
				}

				// ************************** Controller aiming ***********************************
				else
				{
					Vector2 inputVector = new Vector2(
						Input.GetJoyAxis(0, JoyAxis.RightX),
						Input.GetJoyAxis(0, JoyAxis.RightY)
					);


					if (inputVector.Length() >= deadzone)
					{
						targetAngle = inputVector.Angle();
					}

					float x = Mathf.Cos((float)targetAngle);
					// Sine of the angle gives the Y component
					float y = Mathf.Sin((float)targetAngle);

					_aimDirection = new Vector2(x, y);
				}
				// launch vector with the force of the launch
				Vector2 launchVector = _aimDirection * LaunchPower;

				// applying the force with the vector to the projectile
				projectileInstance.ApplyForce(launchVector);

				// This one line should create a timer and wait for it to time out. This allows for auto-shooting when method is called in _process.
				
				if (_canBurst == true)
				{
					await ToSignal(GetTree().CreateTimer(0.1f), SceneTreeTimer.SignalName.Timeout);
					_canBurst = false;
					_canShoot = true;
					Shoot();
				}
				await ToSignal(GetTree().CreateTimer(Global.Instance.FireRateAutoFighter), SceneTreeTimer.SignalName.Timeout);

				_canBurst = true;
				_canShoot = true;
			}
		}
	}
}
