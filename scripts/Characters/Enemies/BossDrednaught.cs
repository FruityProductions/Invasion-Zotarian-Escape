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
	public int MaxHealth = 1000;
	
	//Position the ship is moving towards
	private Vector2 _targetPosition;
	//set isMoving = true in _Process
	private bool _isMoving = false;
	private int _currentHealth;
	//Current state of BossState<enum>
	private BossState _currentState;
	//Length of time before boss moves positions. 
	private Timer _stateTimer;
	
	//Timer for missle attacks
	private Timer _attackTimer;
	private int _speed = 200;

	public override void _Ready()
	{
		//Set up timers
		_stateTimer = new Timer();
		_stateTimer.OneShot = true;
		AddChild(_stateTimer);
		_stateTimer.Timeout += OnStateTimerTimeout;
		
		_attackTimer = GetNode<Timer>("AttackTimer");
		_attackTimer.Timeout += OnAttackTimerTimeout;
		
		//Set up bullet scene and get spawn points
		BulletScene = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/AutoCannonBullet.tscn");
		BulletSpawnPoint1 = GetNode<Marker2D>("BulletSpawnPoint1");
		BulletSpawnPoint2 = GetNode<Marker2D>("BulletSpawnPoint2");
		_currentHealth = MaxHealth;

		//Start the boss by calling ChangeState.intro
		ChangeState(BossState.intro);
	}
	private void ChangeState(BossState newState)
	{
		//currentState is changed to newState
		_currentState = newState;
		switch(_currentState)
		{
			case BossState.intro:
				GlobalPosition = new Vector2(-50, -400);
				Move(new Vector2(-50, -40));
				_currentState = BossState.firstCorner;
				break;
			
			case BossState.firstCorner:
				Move(new Vector2(-50, -40));
				//_current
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
		switch(_currentState)
		{
			case BossState.intro:
				ChangeState(BossState.firstCorner);
				break;
			case BossState.firstCorner:
				ChangeState(BossState.secondCorner);
				break;
				case BossState.secondCorner:
				ChangeState(BossState.thirdCorner);
				break;
				case BossState.thirdCorner:
				ChangeState(BossState.lastCorner);
				break;
				case BossState.lastCorner:
				ChangeState(BossState.firstCorner);
				break;
		}
	}
	private void Move(Vector2 target)
	{
		_targetPosition = target;
		_isMoving = true;
	}
	
	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("player_bullet"))
		{
			TakeDamage(10);
			body.QueueFree(); // destroy bullet
		}
	}
	public override void _Process(double delta)
	{
		if (!_isMoving) return;

		Vector2 direction = _targetPosition - GlobalPosition;

		if (direction.Length() < 5f)
		{
			GlobalPosition = _targetPosition;
			_isMoving = false;
			_stateTimer.Start(2f);
			return;
		}

		direction = direction.Normalized();

		GlobalPosition += direction * _speed * (float)delta;
	}
	private void OnAttackTimerTimeout()
	{
		Shoot();
	}
	
	private void TakeDamage(int amount)
	{
		_currentHealth -= amount;

		if (_currentHealth < MaxHealth / 2)
		{
			EnterPhase2();
		}

		if (_currentHealth <= 0)
		{
			Die();
		}
	}

	private void EnterPhase2()
	{
		GD.Print("Phase 2!");

		_attackTimer.WaitTime = 0.5f; // faster attacks
	}
	private void Shoot()
	{
		if (BulletScene == null)
		{
			GD.PrintErr("BulletScene is NULL");
			return;
		}

		if (BulletSpawnPoint1 == null || BulletSpawnPoint2 == null)
		{
			GD.PrintErr("Spawn points are NULL");
			return;
		}

		var bullet1 = BulletScene.Instantiate<Node2D>();
		var bullet2 = BulletScene.Instantiate<Node2D>();

		bullet1.GlobalPosition = BulletSpawnPoint1.GlobalPosition;
		bullet2.GlobalPosition = BulletSpawnPoint2.GlobalPosition;

		AddChild(bullet1);
		AddChild(bullet2);

		GD.Print("Boss fired");
	}
	private void Die()
	{
		GD.Print("Boss defeated");

		QueueFree();
	}

}
