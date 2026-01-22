using Godot;
using System;

public partial class MachineGunFighter : Turret
{
	[Export] public PackedScene ProjectileScene;
	[Export] public float LaunchPower { get; set; } = 5000f;
	[Export] public float FireRate { get; set; } = 1f;
	[Export] public StringName ProjectilesParentGroup { get; set; } = "ProjectilesParent";
	
	private Timer FireTimer;
	private Node _projectilesParent;
	
	private Vector2 mousePos;
	private bool _isFiring = false;
	private Vector2 _aimDirection;
	private Vector2 aimDirection1 ;
	private Vector2 aimDirection2;
	
	public override void _Ready()
	{
		// Find the projectiles parent node
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);
		
		if (ProjectileScene == null)
		{
			GD.PrintErr("ERROR: ProjectileScene is NOT assigned in the inspector!");
		}

		// Setup firing timer
		FireTimer = new Timer
		{
			WaitTime = FireRate,
			OneShot = false,
			Autostart = false
		};
		AddChild(FireTimer);
		FireTimer.Timeout += OnFireTimerTimeout;

	}
public override void _Process(double delta)
{
	mousePos = GetGlobalMousePosition();
	_aimDirection = (mousePos - GlobalPosition).Normalized();
	Rotation = _aimDirection.Angle();
	if(_isFiring = false)
	{
		StopFiring();
	}
}
	
	private void OnFireTimerTimeout()
	{
		GD.Print("Fire Timer Timeout called");
		Shoot();
	}
	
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
	
	public override void Shoot()
	{
		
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
}
