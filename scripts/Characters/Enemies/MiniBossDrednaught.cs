using Godot;
using System;

public partial class MiniBossDrednaught : Enemy
{
	//Signal so BossDrednaught knows when this mini boss dies
	[Signal] public delegate void DiedEventHandler();
	
	//Set by BossDrednaught when spawning
	public Node2D Towership;
	public PackedScene BulletScene;
	public Vector2 TargetCorner;
	
	private bool _isDead = false;
	private bool _isMovingIn = true;
	private float _moveSpeed = 500f;
	private ProgressBar _healthBar;
	private Marker2D _bulletSpawnPoint;
	private Node2D _sprite;
	
	public override void _Ready()
	{
		AddToGroup("Spiders");
		AddToGroup("Enemies");
		_health = 250f;
		_healthBar = GetNode<ProgressBar>("HealthBar");
		_healthBar.MaxValue = 250f;
		_healthBar.Value = _health;
		_bulletSpawnPoint = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint");
		//Get sprite node for rotation — assumes same scene structure as main boss
		_sprite = GetNode<Node2D>("Sprite2D");
		
		var hitArea = GetNode<Area2D>("Sprite2D/HitArea");
		hitArea.BodyEntered += OnBodyEntered;
		
		//Face the tower on spawn
		FacePlayer();
	}
	public override void _Process(double delta)
	{
		if (!_isMovingIn) return;

		//set direction to the corner
		Vector2 dir = TargetCorner - GlobalPosition;
		
		//use less than 5 because float is too precisw to fall on the exact spot
		if (dir.Length() < 5f)
		{
			//put miniboss in correct corner
			GlobalPosition = TargetCorner;
			_isMovingIn = false;
			//Boss must face player to shoot at it
			FacePlayer();
			return;
		}

		//Movement added here at speed of _moveSpeed
		GlobalPosition += dir.Normalized() * _moveSpeed * (float)delta;
	}	
	
	private void FacePlayer()
	{
		//Check to see if towership or miniboss sprite are null. If so do not do this
		if (Towership == null || _sprite == null) return;
		//set vector2 to face player
		Vector2 direction = (Towership.GlobalPosition - GlobalPosition).Normalized();
		//rotate sprite 90 degrees using Mathf.Pi / 2
		_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	}
	
	public void Shoot()
	{
		if (BulletScene == null || Towership == null) return;
		FacePlayer();
		var bullet = BulletScene.Instantiate<BossBullet>();
		bullet.GlobalPosition = _bulletSpawnPoint.GlobalPosition;
		Vector2 dir = (Towership.GlobalPosition - GlobalPosition).Normalized();
		bullet.Direction = dir;
		bullet.Rotation = dir.Angle();
		GetParent().AddChild(bullet);
	}
	
	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("PlayerBullets"))
		{
			if (body is Bullet bullet)
			{
				TakeDamage(bullet._attackDamage);
				UpdateHealthBar();
				body.QueueFree();
			}
		}
	}
	public void UpdateHealthBar()
	{
		if (_healthBar != null)
			_healthBar.Value = _health;
	}

	public override void Die()
	{		
		if (_isDead) return; 
		//Spawn explosion at this position
		var explosionScene = GD.Load<PackedScene>("res://scenes/Effects/BossExplosion.tscn");
		if (explosionScene != null)
		{
			var explosion = explosionScene.Instantiate<Node2D>();
			explosion.GlobalPosition = GlobalPosition;
			GetParent().AddChild(explosion);
		}

		//Notify BossDrednaught that this mini boss is dead
		EmitSignal(SignalName.Died);
		QueueFree();
	}
}
