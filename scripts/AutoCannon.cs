using Godot;
using System;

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
	public string ShootAction { get; private set; } = "Shoot";

	[Export]
	public float FireRate { get; private set; } = 0.25f;

	/***************************************************Private Variable Declaration*************************/

	public PackedScene ProjectileScene { get; set; } = GD.Load<PackedScene>("res://scenes/AutoCannonBullet.tscn");

	// Private fields have _ leading their name GDScript naming convention
	private Vector2 _aimDirection;
	private Node _projectilesParent;

	// private variable to prevent multiple shots while awaiting fireRateTimer
	private bool canShoot = true;


	/*************************************************** Ready ***********************************************/
	public override void _Ready()
	{
		// Assigning the first node in the tree that matches the group name to a variable
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);

		// Checking to see if projectile parent group is empty
		if (_projectilesParent == null) GD.PushWarning("No projectiles parent found in projectiles group " + ProjectilesParentGroup);

	}

	/***************************************************Process***********************************************/
	public override void _Process(double delta)
	{
		/******************** Auto-Shoot functionality ****************************/
		// if (Input.IsActionPressed("Shoot"))
		// {
		// 	ShootBullet(ProjectileScene);
		// }	
	}


	/************************************************Functions********************************************/
	// funciton to shoot a projectile, can be any type of scene passed into the method that is of type bullet
	// Using new keyword to hide the previous method
	async public new void Shoot()
	{
		if (canShoot == true)
		{
			canShoot = false;
			// This instantiate creates an instance of a bullet object that is defined as it's created
			Bullet projectileInstance = ProjectileScene.Instantiate<Bullet>();

			// Adding the projectile to shoot to the parent group of projecetiles
			GetTree().Root.AddChild(projectileInstance);

			// Projectile Starts at the global position of the bullet spawn point
			projectileInstance.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint").GlobalPosition;

			// Set the rotation of the bullet to the rotation of the turret, so that it points the correct direction
			projectileInstance.Rotation = Rotation;

			// Getting the global mouse position for use in bullet Direction calculation
			Vector2 mousePosition = GetGlobalMousePosition();

			// Getting the direction to the global mouse position for bullet direction
			_aimDirection = GlobalPosition.DirectionTo(mousePosition);

			// launch vector with the force of the launch
			Vector2 launchVector = _aimDirection * LaunchPower;

			// applying the force with the vector to the projectile
			projectileInstance.ApplyForce(launchVector);

			// This one line should create a timer and wait for it to time out. This allows for auto-shooting.
			await ToSignal(GetTree().CreateTimer(FireRate), SceneTreeTimer.SignalName.Timeout);
			
			
			canShoot = true;
		}
	}
}
