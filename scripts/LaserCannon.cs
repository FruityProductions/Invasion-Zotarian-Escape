using Godot;
using System;

public partial class LaserCannon : Node2D
{
	[Export] public PackedScene LaserScene;
	
	[Export] public float FireRate { get; set; } = 0.6f;
	
	[Export]
	public float MaxLaserDistance { get; set; }
	
	[Export]
	public float LaserDuration { get; set; } = 15f;
	
	[Export]
	public int LaserDamage { get; set; } = 50;
	
	[Export] 
	public StringName LasersParentGroup { get; set; } = "LasersParent";
	
	private RayCast2D _laserRay;
	
	private LaserBeam _activeLaser; 

	private Node _lasersParent;

	private Timer _fireTimer;
	
	private RayCast2D _laserRaycast;
	
	private Vector2 _aimDirection;
	
	//************************************************************** Ready **********************************************************/
	public override void _Ready(){
		//setup raycast
		_lasersParent = GetTree().GetFirstNodeInGroup(LasersParentGroup);
		if (LaserScene == null)
		{
			GD.PrintErr("ERROR: LaserScene is NOT assigned in the inspector!");
		}
		
		// Setup firing timer
		_fireTimer = new Timer
		{
			WaitTime = FireRate,
			OneShot = false,
			Autostart = false
		};
		AddChild(_fireTimer);
		_fireTimer.Timeout += OnFireTimerTimeout;
		_laserRay = GetNode<RayCast2D>("LaserRay");
		//laser Ray is disabled until fired.
		//_laserRay.Enabled = false;
	}
	public void SetAimDirection(Vector2 direction)
	{
		//from TowerShip script, SetAimDirection is called, passing parameter: _aimDirection. _aimDirection is direction in this method
		_aimDirection = direction.Normalized();
		GD.Print($"_aimDirection: {_aimDirection}");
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
	}
	
	private void OnFireTimerTimeout()
	{
		Shoot();
	}

	public void Shoot()
	{
		//// Ensure only ONE laser exists
		//if (_activeLaser != null && IsInstanceValid(_activeLaser))
		//{
			//_activeLaser.QueueFree();
			//_activeLaser = null;
		//}

		var laser = LaserScene.Instantiate<LaserBeam>();
		_activeLaser = laser;

		// Add to scene
		if (_lasersParent != null)
			_lasersParent.AddChild(laser);
		else
			AddChild(laser);

		// Spawn from muzzle so laser starts at muzzle
		var muzzle = GetNode<Marker2D>("Muzzle");
		laser.GlobalPosition = muzzle.GlobalPosition;

		// Aim
		laser.Rotation = _aimDirection.Angle();

		// Stretch beam
		//laser.Scale = new Vector2(MaxLaserDistance / 100f, 1f);

		// Flash duration (VERY short)
		Timer flashTimer = new Timer
		{
			WaitTime = 0.08f, // tweak: 0.05–0.12 feels good
			OneShot = true,
			Autostart = true
		};

		laser.AddChild(flashTimer);

		flashTimer.Timeout += () =>
		{
			if (IsInstanceValid(laser))
				laser.QueueFree();

			if (_activeLaser == laser)
				_activeLaser = null;
		};
	}
}
