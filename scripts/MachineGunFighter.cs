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
			_canShoot = false;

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

			// Getting the global mouse position for use in bullet Direction calculation
			Vector2 mousePosition = GetGlobalMousePosition();

			// Getting the direction to the global mouse position for bullet direction
			_aimDirection = GlobalPosition.DirectionTo(mousePosition);

			// launch vector with the force of the launch
			Vector2 launchVector = _aimDirection * LaunchPower;

			// applying the force with the vector to the projectile
			projectileInstance.ApplyForce(launchVector);

			// fire rate delay
			await ToSignal(GetTree().CreateTimer(FireRate), SceneTreeTimer.SignalName.Timeout);

			_canShoot = true;
		}
	}

}
