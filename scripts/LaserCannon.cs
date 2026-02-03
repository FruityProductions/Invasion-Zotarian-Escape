using Godot;
using System;

public partial class LaserCannon : Turret
{
	[Export] public PackedScene LaserScene;
		
	[Export]
	public float LaserDuration { get; set; } = .1f;
	
	[Export]
	public AudioStream _laserSound;
	
//Do not export fire rate because it will be set in global.cs
	public float FireRate { get; set; } = 0f;

	private AudioStreamPlayer2D _laserSoundPlayer;
	
	private LaserBeamTower _activeLaser;

//timer controllin ghow ofter laser fires
	private Timer _fireTimer;
	
	//amount of laser flash
	private Timer _laserDurationTimer;
	
	private Vector2 _aimDirection;
	
	//************************************************************** Ready **********************************************************/
	public override void _Ready(){
		// Setup firing timer
		_fireTimer = new Timer
		{
			WaitTime = Global.Instance.FireRateLaserTower,
			OneShot = false,
			Autostart = false
		};
		_laserDurationTimer = new Timer
		{
			//oneshot because we only want one shot
			OneShot = true,
			//only start when 
			Autostart = false
		};
		AddChild(_laserDurationTimer);
		_laserDurationTimer.Timeout += OnLaserDurationTimeout;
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
		//every frame we want to know the closest enemy
		var target = FindClosestEnemy();
		

	//If enemy is destroyed stop firing. 
		if (target == null)
		{
			StopFiring();
			return; 
		}
		//_aimDirection is a vector pointing to target
		_aimDirection = (target.GlobalPosition - GlobalPosition).Normalized();
		//Rotation is _aimDirection angle
		Rotation = _aimDirection.Angle();

		StartFiring();
		
		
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
		//stop fire timer
		if (_fireTimer != null && !_fireTimer.IsStopped())
		{
			_fireTimer.Stop();
		}
		//clear ativeLaser from screen
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
		{
			_activeLaser.QueueFree();
		}
		//stop LaserDurationTimer
		if(_laserDurationTimer != null && !_laserDurationTimer.IsStopped())
		{
			_laserDurationTimer.Stop();
		}
		//always make activeLaser null regardless of conditions
		_activeLaser = null;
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

	public void Shoot()
{
	var laserFire = GetNode<AnimatedSprite2D>("LaserSprite");
	laserFire.Play("fire");
	if (_laserSoundPlayer != null)
	{
		_laserSoundPlayer.Stop(); // ensures retrigger even if rapidly firing
		_laserSoundPlayer.Play();
	}
	// delete previous
	if (_activeLaser != null && IsInstanceValid(_activeLaser))
		_activeLaser.QueueFree();
	_activeLaser = null;

	var target = FindClosestEnemy();
	if (target == null) { StopFiring(); return; }

	var muzzle = GetNode<Marker2D>("Muzzle");
	var muzzlePos = muzzle.GlobalPosition;

	_aimDirection = (target.GlobalPosition - muzzlePos).Normalized();
	float angle = _aimDirection.Angle();

	var laser = LaserScene.Instantiate<LaserBeamTower>();
	_activeLaser = laser;

	laser.TopLevel = true;

	// IMPORTANT: add to world parent ONCE
	GetTree().CurrentScene.AddChild(laser);

	laser.GlobalPosition = muzzlePos;
	laser.GlobalRotation = angle;

	// match cannon size (since cannon scale is 0.2)
	laser.Scale = new Vector2(0.2f, 0.2f);

	_laserDurationTimer.Stop();
	_laserDurationTimer.Start(LaserDuration);
}

	private void OnLaserDurationTimeout()
	{
		
		_activeLaser.QueueFree();
	}

}
