using Godot;
using System;

public partial class LaserCannon : Turret
{
	[Export] public PackedScene LaserScene;
	
	[Export] public float FireRate { get; set; }
	
	[Export]
	public float MaxLaserDistance { get; set; }
	
	[Export]
	public float LaserDuration { get; set; } = 15f;
	
	[Export]
	public int LaserDamage { get; set; } = 50;
	
	[Export] 
	public StringName LasersParentGroup { get; set; } = "LasersParent";
	
	[Export]
	public AudioStream _laserSound;

	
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

	public void Shoot()
	{
		//how many times is shoot being called?
		GD.Print($"Shoot() called at {Time.GetTicksMsec()}");
		//Get LaserSpriteNode for animation
		var laserBlink = GetNode<AnimatedSprite2D>("LaserSprite");
		//play fire animation
		laserBlink.Play("fire");
		
		//Play laserSound 
		_laserSoundPlayer?.Play();


		//After animation finishes, change back to idle
		laserBlink.AnimationFinished += () =>
		{
			if (IsInstanceValid(laserBlink))
				laserBlink.Play("idle");
		};
		//Instantiate LaserBeam for the LaserScene in the inspector
		var laser = LaserScene.Instantiate<LaserBeam>();
		//set LaserBeam scene to _activeLaser
		_activeLaser = laser;

		AddChild(laser);

		//Aim from muzzle so the laser spawns at the correct position every time
		var muzzle = GetNode<Marker2D>("Muzzle");
		//locate position of muzzle
		Vector2 muzzlePos = muzzle.GlobalPosition;

		var target = FindClosestEnemy();
		
		if (target == null) return;

		//create vector to point to target
		_aimDirection = (target.GlobalPosition - muzzle.GlobalPosition).Normalized();
		
		//create angle for the angle of the lazer from the muzzle
		float angle = _aimDirection.Angle();

		//put laser at eh positon of muzzle
		laser.GlobalPosition = muzzlePos;

		//set the loaction of laser to the corret angle
		laser.GlobalRotation = angle;
	}

}
