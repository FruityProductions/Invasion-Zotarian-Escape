using Godot;
using System;

public partial class MachineGunFighter : Turret
{
	[Export] public PackedScene ProjectileScene;
	[Export] public float LaunchPower { get; set; } = 5000f;
	[Export] public float FireRate { get; set; } = Global.Instance.FireRateMachineFighter;
	[Export] public StringName ProjectilesParentGroup { get; set; } = "ProjectilesParent";

	private Node _projectilesParent;

	private Vector2 _aimDirection;
	private bool _canShoot = true;
	private bool _isLeft = true;
	private int count = 0;

	/************************************* Controller aiming variables *******************************/
	private double deadzone = 0.2;
	private double rotationSpeed = 5.0;
	private double targetAngle;

	public override void _Ready()
	{
		// Find the projectiles parent node
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);

		if (ProjectileScene == null)
		{
			GD.PrintErr("ERROR: ProjectileScene is NOT assigned in the inspector!");
		}
	}


	async public override void Shoot()
	{
		if (_canShoot == true)
		{
			if (Global.Instance.MachineFighterUpgrade == true && count == 1)
			{
				_canShoot = false;
				count = 0;
			}
			else if (Global.Instance.MachineFighterUpgrade == true)
			{
				count++;
				_canShoot=false;
			}
			else
			{
				_canShoot=false;
			}


			// This instantiate creates an instance of a bullet object that is defined as it's created
			Bullet projectileInstance = ProjectileScene.Instantiate<Bullet>();

			// Set the rotation of the bullet to the rotation of the turret, so that it points the correct direction
			projectileInstance.Rotation = GlobalRotation;

			// Adding the projectile to shoot to the parent group of projectiles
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

			// fire rate delay
			if (!(Global.Instance.MachineFighterUpgrade == true && count == 0))
			{
				await ToSignal(GetTree().CreateTimer(FireRate), SceneTreeTimer.SignalName.Timeout);
			}

			_canShoot = true;
		}
	}

}
