using Godot;
using System;

public partial class AutoCannon : Node2D
{
	/************************************************ Variable Exports ***********************************/
	// Projectile Parent Group name 
	[Export]
	public StringName ProjectilesParentGroup {get; private set;} = "ProjectilesParent";

	// Packed Projectile scene variable selectable from client
	[Export]
	public PackedScene ProjectileScene {get; private set;}

	// Launch power variable exported to godot client
	[Export]
	public float LaunchPower {get; set; } = 40000f;

	// String name shoot action to be called from project settings.
	[Export]
	public string ShootAction {get; private set;} = "Shoot";

	/***************************************************Private Variable Declaration*************************/
	private Vector2 _aimDirection;

	public override void _Process(double delta)
	{
		/**************************** Aiming ************************************/
		// setting the vector of the mouse position vairable to the global mouse position method from godot
		Vector2 mousePosition = GetGlobalMousePosition();

		// the turret rotation is equal to the angle of where the mouse position is
		Rotation = GetAngleTo(mousePosition);


		/******************** Auto-Shoot functionality ****************************/
		if (Input.IsActionPressed("Shoot"))
		{
			ShootBullet(ProjectileScene);
		}	
	}

	/************************************************Functions********************************************/
	// funciton to shoot a projectile, can be any type of scene passed into the method that is of type bullet
	public void ShootBullet(PackedScene projectileToShoot)
	{
		// This instantiate creates an instance of a bullet object that is defined as it's created
		Bullet projectileInstance = projectileToShoot.Instantiate<Bullet>();
		
		// Adding the projectile to shoot to the parent group of projecetiles
		AddChild(projectileInstance);
		
		// Projectile Starts at the global position of the bullet spawn point
		projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint").GlobalPosition;

		// Set the rotation of the bullet to the rotation of the turret, so that it points the correct direction
		projectileInstance.Rotation = Rotation;

		// Getting the global mouse position for use in aim Direction calculation
		Vector2 mousePosition = GetGlobalMousePosition();

		// Getting the direction to the global mouse position for aiming
		_aimDirection = GlobalPosition.DirectionTo(mousePosition);

		// launch vector with the force of the launch
		Vector2 launchVector = _aimDirection * LaunchPower;

		// applying the force with the vector to the projectile
		projectileInstance.ApplyForce(launchVector);
	}
}
