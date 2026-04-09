using Godot;
using System;

public partial class MachineGun : Turret
{
	[Export] public PackedScene ProjectileScene;
	[Export] public float LaunchPower { get; set; } = 5000f;
	public float FireRate { get; set; } = Global.Instance.FireRateMachineTower;
	[Export] public StringName ProjectilesParentGroup { get; set; } = "ProjectilesParent";
	

	private Node _projectilesParent;
	
	private Vector2 _aimDirection;
	private Vector2 aimDirection1 ;
	private Vector2 aimDirection2;
	private bool _isLeft = false;
	private bool _canShoot = true;
	private AudioStreamPlayer2D _fireSound;
	public override void _Ready()
	{
		_fireSound = GetNode<AudioStreamPlayer2D>("FireSound");
		// Find the projectiles parent node
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);
		
		if (ProjectileScene == null)
		{
			GD.PrintErr("ERROR: ProjectileScene is NOT assigned in the inspector!");
		}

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
	private Node2D FindClosestEnemy()
	{
		//closest will loop through every spider and end with the closest
		Node2D closest = null; 
		float minDist = 999999999;

		// Loop through all nodes in the "Enemies" group
		foreach (Node node in GetTree().GetNodesInGroup("Enemies"))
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
	
	public new async void Shoot()
	{
		if (_canShoot)
		{
			_canShoot = false;
			_fireSound.Play();
			if (Global.Instance.MachineTowerUpgrade)
			{
				if (ProjectileScene == null) return;
				//set target to closest enemy
				var target = FindClosestEnemy();
				
				//Set bullet spawn point to global position
				var bulletSpawnPoint1 = GetNode<Marker2D>("BulletSpawnPoint1");
				var bulletSpawnPoint1Position = bulletSpawnPoint1.GlobalPosition;
				
				//Set bullet spawn point to global position
				var bulletSpawnPoint2 = GetNode<Marker2D>("BulletSpawnPoint2");
				var bulletSpawnPoint2Position = bulletSpawnPoint2.GlobalPosition;
								
				//Instantiate both bullets
				var bullet1 = ProjectileScene.Instantiate<Bullet>();
				var bullet2 = ProjectileScene.Instantiate<Bullet>();
				bullet1.Rotation = GlobalRotation;
				bullet2.Rotation = GlobalRotation;

				//Check if null before shooting
				if (target == null) return;

				//set aim direction for both bullets
				aimDirection1 = (target.GlobalPosition - bulletSpawnPoint1Position).Normalized();
				aimDirection2 = (target.GlobalPosition - bulletSpawnPoint2Position).Normalized();

				
				//Position the bullets at the spawn points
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

				await ToSignal(GetTree().CreateTimer(Global.Instance.FireRateMachineTower), SceneTreeTimer.SignalName.Timeout);

				_canShoot = true;
			}

			else if (!Global.Instance.MachineTowerUpgrade)
			{
				Bullet bullet = ProjectileScene.Instantiate<Bullet>();
				bullet.Rotation = GlobalRotation;

				//GetTree().Root.AddChild(bullet);

				// alternating barrels before upgrade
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
				
				// finding target
				var target = FindClosestEnemy();
				
				if (target == null) return;
				// We can use the bullet's global position here because it's at the same spot as the starting position
				var aimDirection = (target.GlobalPosition - bullet.GlobalPosition).Normalized();

				_projectilesParent.AddChild(bullet);
				bullet.ApplyForce(aimDirection * LaunchPower);

				await ToSignal(GetTree().CreateTimer(Global.Instance.FireRateMachineTower), SceneTreeTimer.SignalName.Timeout);


				_canShoot = true;
			}
		}
	}
}
