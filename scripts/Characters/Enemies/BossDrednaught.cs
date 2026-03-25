using Godot;
using System;

public partial class BossDrednaught : Area2D
{
	public enum BossState
	{
		intro,
		firstCorner,
		secondCorner,
		thirdCorner,
		lastCorner	
	}
	
	public PackedScene BulletScene;
	public Marker2D BulletSpawnPoint1;
	public Marker2D BulletSpawnPoint2;
	public Marker2D BulletSpawnPoint3;
	public Marker2D BulletSpawnPoint4;

	public int MaxHealth = 1000;
	
	//Towership is accessed so the boss can aim at it
	private Node2D _towership;
	//Using sprite for rotation instead of boss node to preserve smooth movement. 
	private Node2D _sprite;

	//Corners the boss will move to
	private Vector2 _targetPosition;
	//Only do certain things in process while moving
	private bool _isMoving = false;

	private int _currentHealth;
	//Keep track of the state of the boss fight
	private BossState _currentState;

	//How long the boss hangs out in the corner
	private Timer _stateTimer;

	private int _speed = 300;
	private int _bulletSpeed = 600;

	public override void _Ready()
	{
		_sprite = GetNode<Node2D>("Sprite2D");

		//Get towership node
		_towership = GetNodeOrNull<Node2D>("/root/main/TowerShip1");

		//set up state timer
		_stateTimer = new Timer();
		_stateTimer.OneShot = true;
		AddChild(_stateTimer);
		_stateTimer.Timeout += OnStateTimerTimeout;

		//Load bullet and spawn points
		BulletScene = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/AutoCannonBullet.tscn");
		BulletSpawnPoint1 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint1");
		BulletSpawnPoint2 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint2");
		BulletSpawnPoint3 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint3");
		BulletSpawnPoint4 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint4");

		_currentHealth = MaxHealth;

		ChangeState(BossState.intro);
	}

	public override void _Process(double delta)
	{
		foreach (Node child in GetChildren())
		{
			if (child is Node2D bullet && bullet.IsInGroup("PlayerBullets"))
			{
				Vector2 forward = new Vector2(Mathf.Cos(bullet.Rotation), Mathf.Sin(bullet.Rotation));
				bullet.GlobalPosition += forward * _bulletSpeed * (float)delta;
			}
		}
		if (!_isMoving) return;

		Vector2 moveDirection = _targetPosition - GlobalPosition;
		
		//I cannot compare 2 float distances because too precise. Check if 5 pixels away instead
		if (moveDirection.Length() < 5f)
		{
			GlobalPosition = _targetPosition;
			_isMoving = false;

			FacePlayer();
			Shoot();

			_stateTimer.Start(2f);
			return;
		}

		moveDirection = moveDirection.Normalized();
		GlobalPosition += moveDirection * _speed * (float)delta;
	}

	private void ChangeState(BossState newState)
	{
		_currentState = newState;

		switch (_currentState)
		{
			case BossState.intro:
				GlobalPosition = new Vector2(-50, -400);
				Move(new Vector2(-50, -40));
				break;

			case BossState.firstCorner:
				Move(new Vector2(-50, -40));
				break;

			case BossState.secondCorner:
				Move(new Vector2(1050, -40));
				break;

			case BossState.thirdCorner:
				Move(new Vector2(1050, 470));
				break;

			case BossState.lastCorner:
				Move(new Vector2(-50, 470));
				break;
		}
	}

	private void OnStateTimerTimeout()
	{
		Vector2 nextTarget = Vector2.Zero;

		switch (_currentState)
		{
			case BossState.intro:
				nextTarget = new Vector2(-50, -40);
				ChangeState(BossState.firstCorner);
				break;

			case BossState.firstCorner:
				nextTarget = new Vector2(1050, -40);
				ChangeState(BossState.secondCorner);
				break;

			case BossState.secondCorner:
				nextTarget = new Vector2(1050, 470);
				ChangeState(BossState.thirdCorner);
				break;

			case BossState.thirdCorner:
				nextTarget = new Vector2(-50, 470);
				ChangeState(BossState.lastCorner);
				break;

			case BossState.lastCorner:
				nextTarget = new Vector2(-50, -40);
				ChangeState(BossState.firstCorner);
				break;
		}
//Face next corner before moving
		FaceTarget(nextTarget);
	}

	private void Move(Vector2 target)
	{
		_targetPosition = target;
		_isMoving = true;
	}


	private void FacePlayer()
	{
		if (_towership == null) return;

		Vector2 direction = (_towership.GlobalPosition - GlobalPosition).Normalized();
		_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	}

	private void FaceTarget(Vector2 target)
	{
		Vector2 direction = (target - GlobalPosition).Normalized();
		_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	}


	private void Shoot()
	{
		if (BulletScene == null || BulletSpawnPoint1 == null || BulletSpawnPoint2 == null)
			return;

		var bullet1 = BulletScene.Instantiate<Bullet>();
		var bullet2 = BulletScene.Instantiate<Bullet>();		
		var bullet3 = BulletScene.Instantiate<Bullet>();
		var bullet4 = BulletScene.Instantiate<Bullet>();
		
		bullet1.AddToGroup("PlayerBullets");
		bullet2.AddToGroup("PlayerBullets");
		bullet3.AddToGroup("PlayerBullets");
		bullet4.AddToGroup("PlayerBullets");

		bullet1.GlobalPosition = BulletSpawnPoint1.GlobalPosition;
		bullet2.GlobalPosition = BulletSpawnPoint2.GlobalPosition;		
		bullet3.GlobalPosition = BulletSpawnPoint3.GlobalPosition;
		bullet4.GlobalPosition = BulletSpawnPoint4.GlobalPosition;
		
		//set direction towards towership
		Vector2 dir1 = (_towership.GlobalPosition - bullet1.GlobalPosition).Normalized();
		Vector2 dir2 = (_towership.GlobalPosition - bullet2.GlobalPosition).Normalized();		
		Vector2 dir3 = (_towership.GlobalPosition - bullet1.GlobalPosition).Normalized();
		Vector2 dir4 = (_towership.GlobalPosition - bullet2.GlobalPosition).Normalized();

		//rotate bullet to face towership
		bullet1.Rotation = dir1.Angle();
		bullet2.Rotation = dir2.Angle();     
		bullet3.Rotation = dir1.Angle();
		bullet4.Rotation = dir2.Angle();

		//Add bullet to scene
		AddChild(bullet1);
		AddChild(bullet2);		
		AddChild(bullet3);
		AddChild(bullet4);
	}

	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("player_bullet"))
		{
			TakeDamage(10);
			body.QueueFree();
		}
	}

	private void TakeDamage(int amount)
	{
		_currentHealth -= amount;

		if (_currentHealth < MaxHealth / 2)
			EnterPhase2();

		if (_currentHealth <= 0)
			Die();
	}

	private void EnterPhase2()
	{
		GD.Print("Phase 2!");
	}

	private void Die()
	{
		GD.Print("Boss defeated");
		QueueFree();
	}
}
