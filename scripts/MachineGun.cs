using Godot;
using System;

public partial class MachineGun : Turret
{
	[Export] public PackedScene ProjectileScene;
	[Export] public float LaunchPower { get; set; } = 10000f;
	[Export] public float FireRate { get; set; } = 0.1f;
	[Export] public StringName ProjectilesParentGroup { get; set; } = "ProjectilesParent";
	
	private Timer FireTimer;
	private Vector2 _aimDirection = Vector2.Right;
	private Node _projectilesParent;
	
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
	
	private void OnFireTimerTimeout()
	{
		Shoot();
	}
	
	public void SetAimDirection(Vector2 direction)
	{
		_aimDirection = direction.Normalized();
	}
	
	public void StartFiring()
	{
		if (FireTimer != null && FireTimer.IsStopped())
		{
			FireTimer.Start();
		}
	}
	
	public void StopFiring()
	{
		if (FireTimer != null && !FireTimer.IsStopped())
		{
			FireTimer.Stop();
		}
	}
	
	public new void Shoot()
	{
		if (ProjectileScene == null) return;
		
		var bullet = ProjectileScene.Instantiate<Bullet>();
		
		// Spawn bullet offset from turret in aim direction
		float spawnOffset = 50f;
		Vector2 spawnPosition = GlobalPosition + (_aimDirection * spawnOffset);
		bullet.GlobalPosition = spawnPosition;
		
		// Add to scene tree
		if (_projectilesParent != null)
		{
			_projectilesParent.AddChild(bullet);
		}
		else
		{
			AddChild(bullet);
		}
		
		// Apply force
		bullet.ApplyForce(_aimDirection * LaunchPower);
	}
}
