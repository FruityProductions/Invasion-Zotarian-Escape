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
	
	//amount of laser flash
	private Timer _laserDurationTimer;
	private Timer _fireRateTimer;
	
	private Vector2 _aimDirection;
	private bool _canShoot = true;
	
	//************************************************************** Ready **********************************************************/
	public override void _Ready(){
		// Setup firing timer
		_fireRateTimer = new Timer();
		_fireRateTimer.OneShot = true;
		_fireRateTimer.Autostart = false;
		AddChild(_fireRateTimer);
		_fireRateTimer.Timeout += () => _canShoot = true;
		_laserDurationTimer = new Timer
		{
			//oneshot because we only want one shot
			OneShot = true,
			//only start when 
			Autostart = false
		};
		AddChild(_laserDurationTimer);
		_laserDurationTimer.Timeout += OnLaserDurationTimeout;
		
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
		Shoot();
	}
	
	public void StopFiring()
	{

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
		Node2D closest = null;
		float minDist = 999999999;

		var enemies = GetTree().GetNodesInGroup("Enemies");
		GD.Print($"[LaserCannon] Enemies in group: {enemies.Count}");
		foreach (Node node in enemies)
		{
			GD.Print($"[LaserCannon] Found: {node.Name} type: {node.GetType()}");
		}

		foreach (Node node in GetTree().GetNodesInGroup("Enemies"))
		{
			if (node is Node2D enemy)
			{
				float dist = enemy.GlobalPosition.DistanceTo(GlobalPosition);
				if (dist < minDist)
				{
					minDist = dist;
					closest = enemy;
				}
			}
		}

		GD.Print($"[LaserCannon] Closest: {(closest != null ? closest.Name : "NULL")}");
		return closest;
	}

	public void Shoot()
	{
		if (!_canShoot) return;

		_canShoot = false;

		var laserFire = GetNode<AnimatedSprite2D>("LaserSprite");
		laserFire.Play("fire");

		if (_laserSoundPlayer != null)
		{
			_laserSoundPlayer.Stop();
			_laserSoundPlayer.Play();
		}
		
		// delete previous laser
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();
		_activeLaser = null;
		
		var target = FindClosestEnemy();
		if (target == null) { _canShoot = true; return; }
		
		var muzzle = GetNode<Marker2D>("Muzzle");
		var muzzlePos = muzzle.GlobalPosition;
		
		_aimDirection = (target.GlobalPosition - muzzlePos).Normalized();
		float angle = _aimDirection.Angle();
		
		var laser = LaserScene.Instantiate<LaserBeamTower>();
		_activeLaser = laser;
		laser.TopLevel = true;
		GetTree().CurrentScene.AddChild(laser);
		laser.GlobalPosition = muzzlePos;
		laser.GlobalRotation = angle;
		laser.Scale = new Vector2(0.2f, 0.2f);
		
		_laserDurationTimer.Stop();
		_laserDurationTimer.Start(LaserDuration);
		
		// Start the fire rate cooldown via timer instead of await
		_fireRateTimer.Start(Global.Instance.FireRateLaserTower);
	}
	
	private void OnLaserDurationTimeout()
	{
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();
		_activeLaser = null;
	}
}
