using Godot;
using System;

public partial class LaserCannonFighter : Turret
{
	/* The fire rate working with laser duration was very hard to figure out. 
	This can probably be simplified. Probably need to look through this code and 
	take out unused variables and blocks. */

	[Export] public PackedScene LaserScene;
	[Export] public AudioStream LaserSound;

	/*I think the global variables should go inside of the shoot method. This way 
	a check can be made for upgrades every shot. This would possibly make 
	upgrades work automatically while being more efficient than working in _Process()*/
	// Global variables
	private float FighterFireRate = Global.Instance.FireRateLaserFighter;
	private float FighterLaserDuration = Global.Instance.LaserDurationFighter;
	//private float FighterLaserDamage = Global.Instance.BulDmgLaserFighter;//Laser Damage goes in the laserBeam class. This won't work here
	private float FighterLaserPitch = Global.Instance.LaserPitchFighter;

	// =========================
	// Runtime objects
	// =========================
	private AudioStreamPlayer2D _laserSoundPlayer;
	private LaserBeam _activeLaser;

	private Timer _fireTimer;
	private Timer _laserDurationTimer;

	private bool _canShoot = true;
	private Vector2 _aimDirection;

	public override void _Ready()
	{
		// Pull values from Global in _Ready()
		/*
		FighterFireRate = Global.Instance.FireRateLaserFighter;
		FighterLaserDuration = Global.Instance.LaserDurationFighter;
		FighterLaserDamage = Global.Instance.BulDmgLaserFighter;
		FighterLaserPitch = Global.Instance.LaserPitchFighter;
		*/

		_laserSoundPlayer = GetNodeOrNull<AudioStreamPlayer2D>("LaserSoundPlayer");
		if (_laserSoundPlayer != null && LaserSound != null)
		{
			_laserSoundPlayer.Stream = LaserSound;
			_laserSoundPlayer.PitchScale = FighterLaserPitch;
		}

		_fireTimer = new Timer
		{
			WaitTime = FighterFireRate,
			OneShot = true,
			Autostart = false
		};
		AddChild(_fireTimer);
		_fireTimer.Timeout += OnFireTimerTimeout;

		_laserDurationTimer = new Timer
		{
			WaitTime = FighterLaserDuration,
			OneShot = true,
			Autostart = false
		};
		AddChild(_laserDurationTimer);
		_laserDurationTimer.Timeout += OnLaserDurationTimeout;

		GetNodeOrNull<AnimatedSprite2D>("LaserSprite")?.Play("idle");
	}

	public override void Shoot()
	{
		if (!_canShoot) return;
		if (LaserScene == null) return;

		_canShoot = false;

		var muzzle = GetNodeOrNull<Node2D>("Muzzle");
		if (muzzle == null)
		{
			_canShoot = true;
			return;
		}




		Vector2 mousePos = GetGlobalMousePosition();
		Vector2 muzzlePos = muzzle.GlobalPosition;
		_aimDirection = (mousePos - muzzlePos).Normalized();
		float angle = _aimDirection.Angle();





		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();

		_activeLaser = LaserScene.Instantiate<LaserBeam>();
		GetTree().Root.AddChild(_activeLaser);

		_activeLaser.GlobalPosition = muzzlePos;
		_activeLaser.GlobalRotation = angle;
		_activeLaser.Scale = new Vector2(0.2f, 0.2f);

		GetNodeOrNull<AnimatedSprite2D>("LaserSprite")?.Play("fire");

		if (_laserSoundPlayer != null)
		{
			_laserSoundPlayer.Stop();
			_laserSoundPlayer.Play();
		}

		_laserDurationTimer.Stop();
		_laserDurationTimer.Start(FighterLaserDuration);

		_fireTimer.WaitTime = FighterFireRate;
		_fireTimer.Start();
	}

	private void OnFireTimerTimeout()
	{
		_canShoot = true;
	}

	private void OnLaserDurationTimeout()
	{
		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();

		_activeLaser = null;
		GetNodeOrNull<AnimatedSprite2D>("LaserSprite")?.Play("idle");
	}

	public void StopFiring()
	{
		_canShoot = true;

		if (_fireTimer != null && !_fireTimer.IsStopped())
			_fireTimer.Stop();

		if (_laserDurationTimer != null && !_laserDurationTimer.IsStopped())
			_laserDurationTimer.Stop();

		if (_activeLaser != null && IsInstanceValid(_activeLaser))
			_activeLaser.QueueFree();

		_activeLaser = null;
		GetNodeOrNull<AnimatedSprite2D>("LaserSprite")?.Play("idle");
	}
}
