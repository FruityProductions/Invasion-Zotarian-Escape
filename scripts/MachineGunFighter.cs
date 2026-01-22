using Godot;
using System;

public partial class MachineGunFighter : Turret
{
	[Export] public PackedScene ProjectileScene;
	[Export] public float LaunchPower { get; set; } = 5000f;
	[Export] public float FireRate { get; set; } = 0.2f;
	[Export] public StringName ProjectilesParentGroup { get; set; } = "ProjectilesParent";

	private Node _projectilesParent;

	//private Vector2 mousePos;
	//private bool _isFiring = false;
	private Vector2 _aimDirection;
	private Vector2 aimDirection1;
	private Vector2 aimDirection2;
	private bool _canShoot = true;
	private bool _isLeft = true;
	private int _shootCount = 0;
	public override void _Ready()
	{
		// Find the projectiles parent node
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);

		if (ProjectileScene == null)
		{
			GD.PrintErr("ERROR: ProjectileScene is NOT assigned in the inspector!");
		}
	}

/*
	public void StartFiring()
	{
		if (FireTimer != null && FireTimer.IsStopped())
		{
			Shoot();
			FireTimer.Start();
			_isFiring = true;
		}
	}

	public void StopFiring()
	{
		if (FireTimer != null && !FireTimer.IsStopped())
		{
			GD.Print("StopFiring called - Timer stopped");

			FireTimer.Stop();
			_isFiring = false;
		}
	}
*/
	async public override void Shoot()
	{
		/*
		if (ProjectileScene == null) return;
	
		Vector2 mousePos = GetGlobalMousePosition();
		
		//Set bullet spawn point to global position
		var bulletSpawnPoint1 = GetNode<Marker2D>("BulletSpawnPoint1");
		var bulletSpawnPoint1Position = bulletSpawnPoint1.GlobalPosition;
		
		//Set bullet spawn point to global position
		var bulletSpawnPoint2 = GetNode<Marker2D>("BulletSpawnPoint2");
		var bulletSpawnPoint2Position = bulletSpawnPoint2.GlobalPosition;
						
		//Instantiate both bullets
		var bullet1 = ProjectileScene.Instantiate<Bullet>();
		var bullet2 = ProjectileScene.Instantiate<Bullet>();
		
		//set aimdirection from spawn point to mouse position
		aimDirection1 = (mousePos - bulletSpawnPoint1Position).Normalized();
		aimDirection2 = (mousePos - bulletSpawnPoint2Position).Normalized();


		
		//Position the bullets at the spawn points using GlowalPosition
		bullet1.GlobalPosition = bulletSpawnPoint1Position;
		bullet2.GlobalPosition = bulletSpawnPoint2Position;

		// Add to scene tree
		if (_projectilesParent != null)
		{
			_projectilesParent.AddChild(bullet1);
			_projectilesParent.AddChild(bullet2);
		}
		else
		{
			AddChild(bullet1);
			AddChild(bullet2);
		}
		
		// Apply force
		bullet1.ApplyForce(aimDirection1 * LaunchPower);
		bullet2.ApplyForce(aimDirection2 * LaunchPower);
	}
	*/

		if (_canShoot == true)
		{
			/******************************** Double shoot action ****************************/
			// If we want this behavior, then we should comment out the  first _canShoot Variable
			/*
			_shootCount += 1;
			if (_shootCount > 1)
			{
				_canShoot = false;
				_shootCount = 0;
			}
			*/
			
			
			
			_canShoot = false;
			// This instantiate creates an instance of a bullet object that is defined as it's created
			Bullet projectileInstance = ProjectileScene.Instantiate<Bullet>();

			// Set the rotation of the bullet to the rotation of the turret, so that it points the correct direction
			projectileInstance.Rotation = GlobalRotation;

			// Adding the projectile to shoot to the parent group of projecetiles
			GetTree().Root.AddChild(projectileInstance);





			/**************************************** Left/Rigth Shoot Action ****************************************/
			// if the variable _isLeft == true, then spawn the bullet at the left barrel, if not spawn it at the right barrel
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
			//projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint").GlobalPosition;



			// Getting the global mouse position for use in bullet Direction calculation
			Vector2 mousePosition = GetGlobalMousePosition();



			// Getting the direction to the global mouse position for bullet direction
			_aimDirection = GlobalPosition.DirectionTo(mousePosition);

			// launch vector with the force of the launch
			Vector2 launchVector = _aimDirection * LaunchPower;

			// applying the force with the vector to the projectile
			projectileInstance.ApplyForce(launchVector);

			// This one line should create a timer and wait for it to time out. This allows for auto-shooting when method is called in _process.
			await ToSignal(GetTree().CreateTimer(FireRate), SceneTreeTimer.SignalName.Timeout);

			_canShoot = true;
		}
	}
}
