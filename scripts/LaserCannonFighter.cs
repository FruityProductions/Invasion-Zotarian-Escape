//using Godot;
//using System;
//
//public partial class LaserCannonFighter : Turret
//{
	//[Export] public PackedScene LaserScene;
	//
	//[Export] public float FireRate { get; set; } = 0.5f;
	//
	//[Export]
	//public float LaserDuration { get; set; } = .15f;
	//
	//[Export]
	//public int LaserDamage { get; set; } = 50;
//
	//
	//[Export]
	//public AudioStream _laserSound;
//
	//private bool _canFire = true;
//
	//private AudioStreamPlayer2D _laserSoundPlayer;
	//
	//private LaserBeam _activeLaser;
//
	//private Timer _laserDurationTimer;
	//
	//private Timer _fireTimer;
	//
	//private Vector2 _aimDirection;
	//
	////************************************************************** Ready **********************************************************/
	//public override void _Ready()
	//{
		//// Setup firing timer
		//_fireTimer = new Timer
		//{
			//WaitTime = FireRate,
			//OneShot = false,
			//Autostart = false
		//};
		//AddChild(_fireTimer);
		//_fireTimer.Timeout += OnFireTimerTimeout;
		//
		//_laserDurationTimer = new Timer
		//{
			//OneShot = true,
			//Autostart = false
		//};
		//AddChild(_laserDurationTimer);
		//_laserDurationTimer.Timeout += OnLaserDurationTimeout;
		//
		//var laserBlink = GetNode<AnimatedSprite2D>("LaserSprite");
		//laserBlink.Play("idle");
//
		////Get audioStreamPlayer2D as LaserSoundPlayer from scene
		//_laserSoundPlayer = GetNode<AudioStreamPlayer2D>("LaserSoundPlayer");
		//if(_laserSoundPlayer != null){
			////assign audio sound to player
			//_laserSoundPlayer.Stream = _laserSound;	
		//}
	//}
//
//
	//public void SetAimDirection(Vector2 direction)
	//{
		////from TowerShip script, SetAimDirection is called, passing parameter: _aimDirection. _aimDirection is direction in this method
		//_aimDirection = direction.Normalized();
	//}
	//public void StartFiring()
	//{
		//if (_fireTimer != null && _fireTimer.IsStopped())
		//{
			//_fireTimer.Start();
		//}
	//}
	//
	//public void StopFiring()
	//{
		//if (_fireTimer != null && !_fireTimer.IsStopped())
		//{
			//_fireTimer.Stop();
		//}
		////if duration timer is up then stop firing
		//if(_laserDurationTimer != null && !_fireTimer.IsStopped())
		//{
			//_laserDurationTimer.Stop();
		//}
		//if (_activeLaser != null && IsInstanceValid(_activeLaser))
		//{
			////clear the laser from screen after firing
			//_activeLaser.QueueFree();
		//}
		//_activeLaser = null;
//
	//}
	//
	//private void OnFireTimerTimeout()
	//{
		//Shoot();
	//}
	////private Node2D FindClosestEnemy()
	////{
		//////closest will loop through every spider and end with the closest
		////Node2D closest = null;
		////float minDist = 999999999;
////
		////// Loop through all nodes in the "Spiders" group
		////foreach (Node node in GetTree().GetNodesInGroup("Spiders"))
		////{
			////
			////if (node is Node2D enemy)
			////{
				////float dist = enemy.GlobalPosition.DistanceTo(GlobalPosition);
				//////if new spider distance is less than current spider distance than switch them
				////if (dist < minDist)
				////{
					//////set minDist to dist if dist is smaller
					////minDist = dist;
					//////closest = the enemy Node
					////closest = enemy;
				////}
			////}
		////}
		//////return closest because it is now the closest enemy node
		////return closest;
	////}
//
	//public override void Shoot()
	//{
		//if (!_canFire || LaserScene == null)
			//return;
//
		////// Find target 1st. If no target, don't fire at all.
		////var target = FindClosestEnemy();
		////if (target == null)
			////return;
//
		////_canFire = false;
//
		//var laserBlink = GetNode<AnimatedSprite2D>("LaserSprite");
		//laserBlink.Play("fire");
//
		//_laserSoundPlayer?.Play();
//
		//// Instantiate laser
		//var laser = LaserScene.Instantiate<LaserBeam>();
		//_activeLaser = laser;
//
		//var muzzle = GetNode<Marker2D>("Muzzle");
		//Vector2 muzzlePos = muzzle.GlobalPosition;
		//Vector2 mousePos = GetGlobalMousePosition();
		//_aimDirection = (mousePos - muzzle.GlobalPosition).Normalized();
		////add angle for rotation to follow enemies
		//float angle = _aimDirection.Angle();
		////Add laser to current scene instead of laser cannon. Laser can scale properly this way
		//GetTree().CurrentScene.AddChild(laser);
		//laser.GlobalPosition = muzzlePos;
		//laser.GlobalRotation = angle;
		//laser.Scale = new Vector2(1f, 0.15f);
//
		//// Free laser after LaserDuration seconds
		//var laserTimer = GetTree().CreateTimer(LaserDuration);
		//laserTimer.Timeout += () =>
		//{
			//if (IsInstanceValid(laser))
				//laser.QueueFree();
			//if(_activeLaser == laser)
				//_activeLaser = null;
		//};
		//// duration timer controls flash lifetime
		//_laserDurationTimer.Stop();
		//_laserDurationTimer.Start(LaserDuration);
	//}
	//private void OnLaserDurationTimeout()
	//{
		//if (_activeLaser != null && IsInstanceValid(_activeLaser))
			//_activeLaser.QueueFree();
		//_activeLaser = null;
//
		//var laserBlink = GetNodeOrNull<AnimatedSprite2D>("LaserSprite");
		//laserBlink?.Play("idle");
	//}
//
//}

using Godot;
using System;

public partial class LaserCannonFighter : Turret
{
	[Export] public PackedScene LaserScene;

	[Export] public float FireRate { get; set; } = 3f;

	[Export] public float LaserDuration { get; set; } = 0.15f;

	[Export] public int LaserDamage { get; set; } = 50;

	[Export] public AudioStream _laserSound;

	private AudioStreamPlayer2D _laserSoundPlayer;
	private LaserBeam _activeLaser;

	private Timer _fireTimer;
	private Timer _laserDurationTimer;

	private Vector2 _aimDirection;

	public override void _Ready()
	{
		_fireTimer = new Timer
		{
			WaitTime = FireRate,
			OneShot = false,
			Autostart = false
		};
		AddChild(_fireTimer);
		_fireTimer.Timeout += OnFireTimerTimeout;

		_laserDurationTimer = new Timer
		{
			OneShot = true,
			Autostart = false
		};
		AddChild(_laserDurationTimer);
		_laserDurationTimer.Timeout += OnLaserDurationTimeout;

		var laserBlink = GetNodeOrNull<AnimatedSprite2D>("LaserSprite");
		laserBlink?.Play("idle");

		_laserSoundPlayer = GetNodeOrNull<AudioStreamPlayer2D>("LaserSoundPlayer");
		if (_laserSoundPlayer != null)
			_laserSoundPlayer.Stream = _laserSound;
	}

	public void StartFiring()
	{
		if (_fireTimer != null && _fireTimer.IsStopped())
			_fireTimer.Start();
	}

	public void StopFiring()
	{
		if (_fireTimer != null && !_fireTimer.IsStopped())
			_fireTimer.Stop();

		if (_laserDurationTimer != null && !_laserDurationTimer.IsStopped())
			_laserDurationTimer.Stop();

		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();

		_activeLaser = null;
	}

	private void OnFireTimerTimeout() => Shoot();

	private Node2D FindClosestEnemy()
	{
		Node2D closest = null;
		float minDist = float.MaxValue;

		foreach (Node node in GetTree().GetNodesInGroup("Spiders"))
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
		return closest;
	}

	public override void Shoot()
	{
		if (LaserScene == null)
			return;

		// delete previous (flash behavior)
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();
		_activeLaser = null;

		var target = FindClosestEnemy();
		if (target == null)
		{
			StopFiring();
			return;
		}

		var muzzle = GetNode<Marker2D>("Muzzle");
		Vector2 muzzlePos = muzzle.GlobalPosition;

		_aimDirection = (target.GlobalPosition - muzzlePos).Normalized();
		float angle = _aimDirection.Angle();

		var laser = LaserScene.Instantiate<LaserBeam>();
		_activeLaser = laser;

		// make it ignore fighter/turret transforms like your towership
		laser.TopLevel = true;
		GetTree().CurrentScene.AddChild(laser);

		laser.GlobalPosition = muzzlePos;
		laser.GlobalRotation = angle;

		// adjust to match your fighter laser visuals
		// (use the same as towership if you want identical thickness)
		laser.Scale = new Vector2(0.2f, 0.2f);

		// sprite blink + sound
		var laserBlink = GetNodeOrNull<AnimatedSprite2D>("LaserSprite");
		laserBlink?.Play("fire");
		_laserSoundPlayer?.Play();

		// duration timer controls flash lifetime
		_laserDurationTimer.Stop();
		_laserDurationTimer.Start(LaserDuration);
	}

	private void OnLaserDurationTimeout()
	{
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();
		_activeLaser = null;

		var laserBlink = GetNodeOrNull<AnimatedSprite2D>("LaserSprite");
		laserBlink?.Play("idle");
	}
}
