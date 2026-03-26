using Godot;
using System;

public partial class BossDrednaught : Enemy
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
	
	private PackedScene SpiderScenePurple;
	private PackedScene SpiderSceneOrange;
	private Timer _spiderSpawnTimer;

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

	private int _speed = 150;
	private int _bulletSpeed = 600;

	public override void _Ready()
	{
		SpiderScenePurple = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderPurple.tscn");
		SpiderSceneOrange = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderOrange.tscn");

		//Get the sprite for rotation to preserve direction and position when moving. Children stay in place this way
		_sprite = GetNode<Node2D>("Sprite2D");
		
		//Set up timer to spawn spiders when moving
		_spiderSpawnTimer = GetNode<Timer>("SpiderSpawnTimer");
		//repeat timer until stopped
		_spiderSpawnTimer.OneShot = false;
		//.5 seconds between each spawn
		_spiderSpawnTimer.WaitTime = .75f;
		_spiderSpawnTimer.Timeout += OnSpiderSpawnTimerTimeout;

		//Get towership node
		_towership = GetNodeOrNull<Node2D>("/root/main/TowerShip1");

		//set up state timer
		_stateTimer = new Timer();
		//Only change states once, so oneshot = true
		_stateTimer.OneShot = true;
		AddChild(_stateTimer);
		_stateTimer.Timeout += OnStateTimerTimeout;

		//Load bullet and spawn points
		BulletScene = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/BossBullet.tscn");
		BulletSpawnPoint1 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint1");
		BulletSpawnPoint2 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint2");
		BulletSpawnPoint3 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint3");
		BulletSpawnPoint4 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint4");

		_currentHealth = MaxHealth;
		//Start boss flow by calling ChangeState for Intro
		ChangeState(BossState.intro);
	}

	public override void _Process(double delta)
	{
		//return from process if the ship is not moving
		if (!_isMoving) return;
		
		//Make vector pointing at the target position
		Vector2 moveDirection = _targetPosition - GlobalPosition;
		
		//I cannot compare 2 float distances because too precise. Check if 5 pixels away instead
		if (moveDirection.Length() < 5f)
		{
			//If close enough set position to _targetPosition
			GlobalPosition = _targetPosition;
			//Stop movement once at _targetPosition
			_isMoving = false;
			
			//After movement, face the player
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
		_spiderSpawnTimer.Stop();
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
		_spiderSpawnTimer.Start();

	}


	private void FacePlayer()
	{
		if (_towership == null) return;

		Vector2 direction = (_towership.GlobalPosition - GlobalPosition).Normalized();
		_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	}

	private void FaceTarget(Vector2 target)
	{
		//Create a vector pointing to the target(next corner) and rotate sprite to that vector
		Vector2 direction = (target - GlobalPosition).Normalized();
		_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	}


	private void Shoot()
	{
		if (BulletScene == null || BulletSpawnPoint1 == null || BulletSpawnPoint2 == null)
			return;

		var bullet1 = BulletScene.Instantiate<BossBullet>();
		var bullet2 = BulletScene.Instantiate<BossBullet>();		
		var bullet3 = BulletScene.Instantiate<BossBullet>();
		var bullet4 = BulletScene.Instantiate<BossBullet>();

		bullet1.GlobalPosition = BulletSpawnPoint1.GlobalPosition;
		bullet2.GlobalPosition = BulletSpawnPoint2.GlobalPosition;		
		bullet3.GlobalPosition = BulletSpawnPoint3.GlobalPosition;
		bullet4.GlobalPosition = BulletSpawnPoint4.GlobalPosition;
		
		//If we want the bullets to move toward the towership and intersect in the center of the screen
		//uncomment out the following 3 lines and set up the variables for direction and rotation accordingly
		//set direction towards towership
		Vector2 dir1 = (_towership.GlobalPosition - bullet1.GlobalPosition).Normalized();
		//Vector2 dir2 = (_towership.GlobalPosition - bullet2.GlobalPosition).Normalized();		
		//Vector2 dir3 = (_towership.GlobalPosition - bullet3.GlobalPosition).Normalized();
		//Vector2 dir4 = (_towership.GlobalPosition - bullet4.GlobalPosition).Normalized();
		
		bullet1.Direction = dir1;
		bullet2.Direction = dir1;
		bullet3.Direction = dir1;
		bullet4.Direction = dir1;
		
		//rotate bullet to face towership
		bullet1.Rotation = dir1.Angle();
		bullet2.Rotation = dir1.Angle();     
		bullet3.Rotation = dir1.Angle();
		bullet4.Rotation = dir1.Angle();

		//GetParent is necessary because the rotation of the bullet
		GetParent().AddChild(bullet1);
		GetParent().AddChild(bullet2);
		GetParent().AddChild(bullet3);
		GetParent().AddChild(bullet4);
			}

	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("player_bullet"))
		{
			TakeDamage(10);
			body.QueueFree();
		}
	}
	private void OnSpiderSpawnTimerTimeout()
	{
		//check to only spawn spiders when moving
		if (!_isMoving) return; 
		//Randomly choose which spider to spawn
		bool spawnPurple = GD.Randf() > 0.5f;
		//Declare spider variable 
		Node2D spider;
		//Create instance based on random choice
		if (spawnPurple)
		{
			spider = SpiderScenePurple.Instantiate<SpiderPurple>();
		}
		else
		{
			spider = SpiderSceneOrange.Instantiate<SpiderOrange>();
		}
		var parent = GetParent();       
		parent.AddChild(spider);        
		spider.GlobalPosition = GlobalPosition; 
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
		var ExplosionScene = GD.Load<PackedScene>("res://scenes/Effects/BossExplosion.tscn");
		var Explosion = ExplosionScene.Instantiate<Node2D>();
		Explosion.GlobalPosition = GlobalPosition; 
		GetParent().AddChild(Explosion);
		QueueFree();
	}
}
