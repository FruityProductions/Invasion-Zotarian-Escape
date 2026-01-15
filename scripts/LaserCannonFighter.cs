using Godot;
using System;

public partial class LaserCannonFighter : Turret
{
	[Export] public PackedScene LaserScene;
	
	[Export] public float FireRate { get; set; } = 3f;
	
	[Export]
	public float LaserDuration { get; set; } = .15f;
	
	[Export]
	public int LaserDamage { get; set; } = 50;

	
	[Export]
	public AudioStream _laserSound;

	private bool _canFire = true;

	private AudioStreamPlayer2D _laserSoundPlayer;
	private RayCast2D _laserBeam; 
	
	private LaserBeam _activeLaser;

	private Node _lasersParent;

	private Timer _fireTimer;
	
	
	private Vector2 _aimDirection;
	
	//************************************************************** Ready **********************************************************/
	public override void _Ready(){
		// Setup firing timer
		_fireTimer = new Timer
		{
			WaitTime = FireRate,
			OneShot = false,
			Autostart = false
		};
		AddChild(_fireTimer);
		_fireTimer.Timeout += OnFireTimerTimeout;
		
		var laserBlink = GetNode<AnimatedSprite2D>("LaserSprite");
		laserBlink.Play("idle");

		//Get audioStreamPlayer2D as LaserSoundPlayer from scene
		_laserSoundPlayer = GetNode<AudioStreamPlayer2D>("LaserSoundPlayer");
		//assign audio sound to player
		_laserSoundPlayer.Stream = _laserSound;
		
		}
	
	/******************************* Process *******************************************************************************************/
	public override void _Process(double delta)
	{
	}

	public void SetAimDirection(Vector2 direction)
	{
		//from TowerShip script, SetAimDirection is called, passing parameter: _aimDirection. _aimDirection is direction in this method
		_aimDirection = direction.Normalized();
	}
	public void StartFiring()
	{
		if (_fireTimer != null && _fireTimer.IsStopped())
		{
			_fireTimer.Start();
		}

	
	}
	
	public void StopFiring()
	{
		if (_fireTimer != null && !_fireTimer.IsStopped())
		{
			_fireTimer.Stop();
		}
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
		{
			//
			_activeLaser.QueueFree();
			_activeLaser = null;
		}
	}
	
	private void OnFireTimerTimeout()
	{
		Shoot();
	}
	private Node2D FindClosestEnemy()
	{
		//closest will loop through every spider and end with the closest
		Node2D closest = null;
		float minDist = 999999999;

		// Loop through all nodes in the "Spiders" group
		foreach (Node node in GetTree().GetNodesInGroup("Spiders"))
		{
			
			if (node is Node2D enemy)
			{
				float dist = enemy.GlobalPosition.DistanceTo(GlobalPosition);
				//if new spider distance is less than current spider distance than switch them
				if (dist < minDist)
				{
					//set minDist to dist if dist is smaller
					minDist = dist;
					//closest = the enemy Node
					closest = enemy;
				}
			}
		}
		//return closest because it is now the closest enemy node
		return closest;
	}

	public override void Shoot()
{
	if (!_canFire || LaserScene == null)
		return;

	// Find target 1st. If no target, don't fire at all.
	var target = FindClosestEnemy();
	if (target == null)
		return;

	_canFire = false;

	var laserBlink = GetNode<AnimatedSprite2D>("LaserSprite");
	laserBlink.Play("fire");

	_laserSoundPlayer?.Play();

	// Instantiate laser
	var laser = LaserScene.Instantiate<LaserBeam>();
	_activeLaser = laser;
	AddChild(laser);

	var muzzle = GetNode<Marker2D>("Muzzle");
	Vector2 muzzlePos = muzzle.GlobalPosition;
	Vector2 mousePos = GetGlobalMousePosition();
	_aimDirection = (mousePos - muzzle.GlobalPosition).Normalized();
	//add angle for rotation to follow enemies
	float angle = _aimDirection.Angle();

	laser.GlobalPosition = muzzlePos;
	laser.GlobalRotation = angle;

	// Free laser after LaserDuration seconds
	var laserTimer = GetTree().CreateTimer(LaserDuration);
	laserTimer.Timeout += () =>
	{
		if (IsInstanceValid(laser))
			laser.QueueFree();

		_activeLaser = null;
	};

	// Cooldown between shots based on FireRate
	var cooldownTimer = GetTree().CreateTimer(FireRate);
	cooldownTimer.Timeout += () => _canFire = true;
}


}
