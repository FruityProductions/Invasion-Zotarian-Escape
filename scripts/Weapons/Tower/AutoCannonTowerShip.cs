using Godot;
using System;

public partial class AutoCannonTowerShip : Turret
{
	[Export]
	public StringName ProjectilesParentGroup { get; private set; } = "ProjectilesParent";
	[Export]
	public float LaunchPower { get; set; } = 40000f;
	
	public PackedScene ProjectileScene { get; set; } = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/AutoCannonBulletTower.tscn");
	private bool _isLeft = false;
	private Timer FireTimer;
	private Node _projectilesParent;
	private Vector2 _aimDirection;
	private bool _canBurst = true;
	private bool _canShoot = true;
	private Sprite2D _sprite;
	
	public override void _Ready()
	{
		_sprite = GetNode<Sprite2D>("Sprite2D");
		// Find the projectiles parent node
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);
		
		if (ProjectileScene == null)
		{
			GD.PrintErr("ERROR: ProjectileScene is NOT assigned!");
		}
		
		// Setup firing timer
		// FireTimer = new Timer
		// {
		// 	WaitTime = Global.Instance.FireRateAutoTower,
		// 	OneShot = false,
		// 	Autostart = false
		// };
		// AddChild(FireTimer);
		// FireTimer.Timeout += OnFireTimerTimeout;
		
	}
	
	public override void _Process(double delta)
	{
		var target = FindClosestEnemy();
		if (target == null)
		{
			return;
		}
		_aimDirection = (target.GlobalPosition - GlobalPosition).Normalized();
		Rotation = _aimDirection.Angle();
		Shoot();
	}
	
	public new async void Shoot()
	{
		if (_canShoot)
		{
			_canShoot = false;
			if (ProjectileScene == null) return;
			
			var target = FindClosestEnemy();
			if (target == null) return;
			
			var bullet = ProjectileScene.Instantiate<AutoCannonBulletTower>();

			bullet.Rotation = GlobalRotation;

			if (_isLeft == true)
			{
				bullet.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint1").GlobalPosition;
				_isLeft = false;
			}
			else
			{
				bullet.GlobalPosition = GetNode<Marker2D>("BulletSpawnPoint2").GlobalPosition;
				_isLeft = true;
			}				
			_aimDirection = (target.GlobalPosition - bullet.GlobalPosition).Normalized();
			// alternating barrels before upgrade
		
			if (_projectilesParent != null)
				_projectilesParent.AddChild(bullet);
			else
				AddChild(bullet);
			
			bullet.ApplyForce(_aimDirection * LaunchPower);

			if (_canBurst == true && Global.Instance.AutoTowerBurstFire)
			{
				await ToSignal(GetTree().CreateTimer(0.1f), SceneTreeTimer.SignalName.Timeout);
				_canBurst = false;
				Shoot();
				_canBurst = true;
			}
			// building anonymous timer and waiting for it to time out
			await ToSignal(GetTree().CreateTimer(Global.Instance.FireRateAutoTower), SceneTreeTimer.SignalName.Timeout);
			_canShoot = true;
		}
	}
	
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
}
