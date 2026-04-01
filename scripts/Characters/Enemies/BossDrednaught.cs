//using Godot;
//using System;
//
//THIS VERSION OF THE BOSS WORKS SAVING FOR JUST IN CASE
//public partial class BossDrednaught : Enemy
//{
	//public enum BossState
	//{
		//intro,
		//firstCorner,
		//secondCorner,
		//thirdCorner,
		//lastCorner	
	//}
	//
	//public PackedScene BulletScene;
	//public Marker2D BulletSpawnPoint1;
	//public Marker2D BulletSpawnPoint2;
	//public Marker2D BulletSpawnPoint3;
	//public Marker2D BulletSpawnPoint4;
	//
	//private PackedScene SpiderScenePurple;
	//private PackedScene SpiderSceneOrange;
	//private Timer _spiderSpawnTimer;
//
	////Towership is accessed so the boss can aim at it
	//private Node2D _towership;
	//
	////Using sprite for rotation instead of boss node to preserve smooth movement. 
	//private Node2D _sprite;
//
	////Corners the boss will move to
	//private Vector2 _targetPosition;
	//
	////Only do certain things in process while moving
	//private bool _isMoving = false;
	//
	//public int MaxHealth = 1000;
	//private ProgressBar _healthBar;
	//
	////Keep track of the state of the boss fight
	//private BossState _currentState;
//
	////How long the boss hangs out in the corner
	//private Timer _stateTimer;
//
	//private int _speed = 150;
	//private int _bulletSpeed = 300;
//
	//public override void _Ready()
	//{
		//BodyEntered += OnBodyEntered;
		//
		////Get node HealthBar and start at max health
		//_healthBar = GetNode<ProgressBar>("HealthBar");
		//_health = MaxHealth; // use Enemy's _health (Parent Class)
		//_healthBar.MaxValue = MaxHealth;
		//_healthBar.Value = MaxHealth;
//
		//SpiderScenePurple = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderPurple.tscn");
		//SpiderSceneOrange = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderOrange.tscn");
//
		//var hitArea = GetNode<Area2D>("Sprite2D/HitArea");
		//hitArea.BodyEntered += OnBodyEntered;
		//
		////Get the sprite for rotation to preserve direction and position when moving. Children stay in place this way
		//_sprite = GetNode<Node2D>("Sprite2D");
		//
		////Set up timer to spawn spiders when moving
		//_spiderSpawnTimer = GetNode<Timer>("SpiderSpawnTimer");
		////repeat timer until stopped
		//_spiderSpawnTimer.OneShot = false;
		////1 seconds between each spawn
		//_spiderSpawnTimer.WaitTime = 1f;
		//_spiderSpawnTimer.Timeout += OnSpiderSpawnTimerTimeout;
//
		////Get towership node
		//_towership = GetNodeOrNull<Node2D>("/root/main/TowerShip1");
//
		////set up state timer
		//_stateTimer = new Timer();
		////Only change states once, so oneshot = true
		//_stateTimer.OneShot = true;
		//AddChild(_stateTimer);
		//_stateTimer.Timeout += OnStateTimerTimeout;
//
		////Load bullet and spawn points
		//BulletScene = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/BossBullet.tscn");
		//BulletSpawnPoint1 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint1");
		//BulletSpawnPoint2 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint2");
		//BulletSpawnPoint3 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint3");
		//BulletSpawnPoint4 = GetNode<Marker2D>("Sprite2D/BulletSpawnPoint4");
//
		////Start boss flow by calling ChangeState for Intro
		//ChangeState(BossState.intro);
	//}
//
	//public override void _Process(double delta)
	//{
		////return from process if the ship is not moving
		//if (!_isMoving) return;
		//
		////Make vector pointing at the target position
		//Vector2 moveDirection = _targetPosition - GlobalPosition;
		//
		////I cannot compare 2 float distances because too precise. Check if 5 pixels away instead
		//if (moveDirection.Length() < 5f)
		//{
			////If close enough set position to _targetPosition
			//GlobalPosition = _targetPosition;
			////Stop movement once at _targetPosition
			//_isMoving = false;
			//
			////After movement, face the player
			//FacePlayer();
			//Shoot();
//
			//_stateTimer.Start(2f);
			//return;
		//}
		////Normalize movement
		//moveDirection = moveDirection.Normalized();
		////Add movement by multiplying direction by speed
		//GlobalPosition += moveDirection * _speed * (float)delta;
	//}
//
	//private void ChangeState(BossState newState)
	//{
		////Only spawn spiders when moving
		//_spiderSpawnTimer.Stop();
		////Change to the new state passed in and use switch to perform specified actions
		//_currentState = newState;
//
		//switch (_currentState)
		//{
			//case BossState.intro:
				//GlobalPosition = new Vector2(-50, -400);//Off screen above top left corner
				////Move to top left corner
				//Move(new Vector2(-50, -40));
				//break;
//
			//case BossState.firstCorner:
				//Move(new Vector2(-50, -40));//Top left corner
				//break;
//
			//case BossState.secondCorner:
				//Move(new Vector2(1050, -40));//Top right corner
				//break;
//
			//case BossState.thirdCorner:
				//Move(new Vector2(1050, 470));//Bottom right corner
				//break;
//
			//case BossState.lastCorner:
				//Move(new Vector2(-50, 470));//Bottom left corner
				//break;
		//}
	//}
//
	//private void OnStateTimerTimeout()
	//{
		//Vector2 nextTarget = Vector2.Zero;
//
		//switch (_currentState)
		//{
			//case BossState.intro:
				//nextTarget = new Vector2(-50, -40);
				//ChangeState(BossState.firstCorner);
				//break;
//
			//case BossState.firstCorner:
				//nextTarget = new Vector2(1050, -40);
				//ChangeState(BossState.secondCorner);
				//break;
//
			//case BossState.secondCorner:
				//nextTarget = new Vector2(1050, 470);
				//ChangeState(BossState.thirdCorner);
				//break;
//
			//case BossState.thirdCorner:
				//nextTarget = new Vector2(-50, 470);
				//ChangeState(BossState.lastCorner);
				//break;
//
			//case BossState.lastCorner:
				//nextTarget = new Vector2(-50, -40);
				//ChangeState(BossState.firstCorner);
				//break;
		//}
		////Face next corner before moving
		//FaceTarget(nextTarget);
	//}
//
	//private void Move(Vector2 target)
	//{
		//_targetPosition = target;
		//_isMoving = true;
		//_spiderSpawnTimer.Start();
	//}
//
	//private void FacePlayer()
	//{
		//if (_towership == null) return;
//
		//Vector2 direction = (_towership.GlobalPosition - GlobalPosition).Normalized();
		//_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	//}
//
	//private void FaceTarget(Vector2 target)
	//{
		////Create a vector pointing to the target(next corner) and rotate sprite to that vector
		//Vector2 direction = (target - GlobalPosition).Normalized();
		//_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	//}
//
	//private void Shoot()
	//{
		//if (BulletScene == null || BulletSpawnPoint1 == null || BulletSpawnPoint2 == null)
			//return;
//
		//var bullet1 = BulletScene.Instantiate<BossBullet>();
		//var bullet2 = BulletScene.Instantiate<BossBullet>();		
		//var bullet3 = BulletScene.Instantiate<BossBullet>();
		//var bullet4 = BulletScene.Instantiate<BossBullet>();
//
		//bullet1.GlobalPosition = BulletSpawnPoint1.GlobalPosition;
		//bullet2.GlobalPosition = BulletSpawnPoint2.GlobalPosition;		
		//bullet3.GlobalPosition = BulletSpawnPoint3.GlobalPosition;
		//bullet4.GlobalPosition = BulletSpawnPoint4.GlobalPosition;
		//
		//Vector2 dir1 = (_towership.GlobalPosition - bullet1.GlobalPosition).Normalized();
		//
		//bullet1.Direction = dir1;
		//bullet2.Direction = dir1;
		//bullet3.Direction = dir1;
		//bullet4.Direction = dir1;
		//
		//bullet1.Rotation = dir1.Angle();
		//bullet2.Rotation = dir1.Angle();     
		//bullet3.Rotation = dir1.Angle();
		//bullet4.Rotation = dir1.Angle();
//
		//GetParent().AddChild(bullet1);
		//GetParent().AddChild(bullet2);
		//GetParent().AddChild(bullet3);
		//GetParent().AddChild(bullet4);
	//}
//
	//private void OnBodyEntered(Node body)
	//{
		//GD.Print("Boss body entered: ", body.Name, " groups: ", body.GetGroups());
		//if (body.IsInGroup("PlayerBullets"))
		//{
			//if (body is Bullet bullet)
			//{
//
				//TakeDamage(bullet._attackDamage);
				//UpdateHealthBar();
				//body.QueueFree();
			//}
		//}
	//}
//
	//private void OnSpiderSpawnTimerTimeout()
	//{
		//if (!_isMoving) return;
		//bool spawnPurple = GD.Randf() > 0.5f;
		//Node2D spider;
		//if (spawnPurple)
		//{
			//spider = SpiderScenePurple.Instantiate<SpiderPurple>();
		//}
		//else
		//{
			//spider = SpiderSceneOrange.Instantiate<SpiderOrange>();
		//}
		////I need to add to parent because I do not want spider movement tied to boss node. I add
		////spider to the root
		//var parent = GetParent();
		//parent.AddChild(spider);
		//spider.GlobalPosition = GlobalPosition;
	//}
	//public void UpdateHealthBar()
	//{
		////I made this a method so I can call it from enemy.TakeDamage() to update the health bar correctly.
		//if (_healthBar != null)
			//_healthBar.Value = _health;
	//}
	//private void EnterPhase2()
	//{
		//GD.Print("Phase 2!");
	//}
//
	//public override async void Die()
	//{
		//GD.Print("Boss defeated");
//
		//var explosionScene = GD.Load<PackedScene>("res://scenes/Effects/BossExplosion.tscn");
		//var explosion = explosionScene.Instantiate<Node2D>();
		//explosion.GlobalPosition = GlobalPosition;
		//GetParent().AddChild(explosion);
//
		////Make boss disappear during explosion
		//Visible = false;
		//SetProcess(false);
		//SetPhysicsProcess(false);
//
		//await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
//
		//var gameController = GetNodeOrNull<GameController>("/root/main/GameController");
		//if (gameController != null)
		//{
			//gameController.ReturnToMenu();
		//}
		//else
		//{
			//GD.Print("GameController not found");
		//}
//
		//QueueFree();
	//}
	//
//}
using Godot;
using System;
using System.Collections.Generic;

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
	
	public int MaxHealth = 1000;
	private ProgressBar _healthBar;
	
	//Keep track of the state of the boss fight
	private BossState _currentState;

	//How long the boss hangs out in the corner
	private Timer _stateTimer;

	private int _speed = 150;
	private int _bulletSpeed = 300;

	//Phase 2 tracking
	private bool _isPhase2 = false;

	//Keep references to mini-bosses so we can check when they're all dead
	private List<MiniBossDrednaught> _miniBosses = new List<MiniBossDrednaught>();

	//Mini boss scene
	private PackedScene _miniBossScene;

	//Phase 2 shoot timer — mini bosses shoot on an interval
	private Timer _phase2ShootTimer;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		
		//Get node HealthBar and start at max health
		_healthBar = GetNode<ProgressBar>("HealthBar");
		_health = MaxHealth; // use Enemy's _health (Parent Class)
		_healthBar.MaxValue = MaxHealth;
		_healthBar.Value = MaxHealth;

		SpiderScenePurple = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderPurple.tscn");
		SpiderSceneOrange = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderOrange.tscn");

		var hitArea = GetNode<Area2D>("Sprite2D/HitArea");
		hitArea.BodyEntered += OnBodyEntered;
		
		//Get the sprite for rotation to preserve direction and position when moving. Children stay in place this way
		_sprite = GetNode<Node2D>("Sprite2D");
		
		//Set up timer to spawn spiders when moving
		_spiderSpawnTimer = GetNode<Timer>("SpiderSpawnTimer");
		//repeat timer until stopped
		_spiderSpawnTimer.OneShot = false;
		//1 seconds between each spawn
		_spiderSpawnTimer.WaitTime = 1f;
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

		//Load mini boss scene — you'll need to create this scene in Godot
		_miniBossScene = GD.Load<PackedScene>("res://scenes/Characters/Enemies/MiniBossDrednaught.tscn");

		//Set up phase 2 shoot timer — fires every 2 seconds
		_phase2ShootTimer = new Timer();
		_phase2ShootTimer.OneShot = false;
		_phase2ShootTimer.WaitTime = 2f;
		AddChild(_phase2ShootTimer);
		_phase2ShootTimer.Timeout += OnPhase2ShootTimerTimeout;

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
		//Normalize movement
		moveDirection = moveDirection.Normalized();
		//Add movement by multiplying direction by speed
		GlobalPosition += moveDirection * _speed * (float)delta;
	}

	private void ChangeState(BossState newState)
	{
		//Only spawn spiders when moving
		_spiderSpawnTimer.Stop();
		//Change to the new state passed in and use switch to perform specified actions
		_currentState = newState;

		switch (_currentState)
		{
			case BossState.intro:
				GlobalPosition = new Vector2(-50, -400);//Off screen above top left corner
				//Move to top left corner
				Move(new Vector2(-50, -40));
				break;

			case BossState.firstCorner:
				Move(new Vector2(-50, -40));//Top left corner
				break;

			case BossState.secondCorner:
				Move(new Vector2(1050, -40));//Top right corner
				break;

			case BossState.thirdCorner:
				Move(new Vector2(1050, 470));//Bottom right corner
				break;

			case BossState.lastCorner:
				Move(new Vector2(-50, 470));//Bottom left corner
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
		
		Vector2 dir1 = (_towership.GlobalPosition - bullet1.GlobalPosition).Normalized();
		
		bullet1.Direction = dir1;
		bullet2.Direction = dir1;
		bullet3.Direction = dir1;
		bullet4.Direction = dir1;
		
		bullet1.Rotation = dir1.Angle();
		bullet2.Rotation = dir1.Angle();     
		bullet3.Rotation = dir1.Angle();
		bullet4.Rotation = dir1.Angle();

		GetParent().AddChild(bullet1);
		GetParent().AddChild(bullet2);
		GetParent().AddChild(bullet3);
		GetParent().AddChild(bullet4);
	}

	private void OnBodyEntered(Node body)
	{
		GD.Print("Boss body entered: ", body.Name, " groups: ", body.GetGroups());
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

	private void OnSpiderSpawnTimerTimeout()
	{
		if (!_isMoving) return;
		bool spawnPurple = GD.Randf() > 0.5f;
		Node2D spider;
		if (spawnPurple)
		{
			spider = SpiderScenePurple.Instantiate<SpiderPurple>();
		}
		else
		{
			spider = SpiderSceneOrange.Instantiate<SpiderOrange>();
		}
		//I need to add to parent because I do not want spider movement tied to boss node. I add
		//spider to the root
		var parent = GetParent();
		parent.AddChild(spider);
		spider.GlobalPosition = GlobalPosition;
	}

	public void UpdateHealthBar()
	{
		//I made this a method so I can call it from enemy.TakeDamage() to update the health bar correctly.
		if (_healthBar != null)
			_healthBar.Value = _health;
	}

	private void EnterPhase2()
	{
		GD.Print("Phase 2!");
		_isPhase2 = true;

		//Stop phase 1 activity
		_spiderSpawnTimer.Stop();
		_stateTimer.Stop();
		_isMoving = false;

		//Hide the main boss during phase 2
		Visible = false;
		SetProcess(false);

		//Spawn 4 mini bosses, one in each corner
		Vector2[] corners = new Vector2[]
		{
			new Vector2(-50, -40),   //Top left
			new Vector2(1050, -40),  //Top right
			new Vector2(1050, 470),  //Bottom right
			new Vector2(-50, 470)    //Bottom left
		};

		_miniBosses.Clear();
		foreach (Vector2 corner in corners)
		{
			var miniBoss = _miniBossScene.Instantiate<MiniBossDrednaught>();
			miniBoss.GlobalPosition = corner;
			//Pass towership reference and bullet scene so mini boss can shoot
			miniBoss.Towership = _towership;
			miniBoss.BulletScene = BulletScene;
			//When a mini boss dies, check if all are dead
			miniBoss.Died += OnMiniBossDied;
			GetParent().AddChild(miniBoss);
			_miniBosses.Add(miniBoss);
		}

		//Start the phase 2 shoot timer so mini bosses shoot together
		_phase2ShootTimer.Start();
	}

	private void OnPhase2ShootTimerTimeout()
	{
		//Tell each living mini boss to shoot at the tower
		foreach (var miniBoss in _miniBosses)
		{
			if (IsInstanceValid(miniBoss) && !miniBoss.IsQueuedForDeletion())
			{
				miniBoss.Shoot();
			}
		}
	}

	private void OnMiniBossDied()
	{
		//Check if all mini bosses are gone
		bool allDead = true;
		foreach (var miniBoss in _miniBosses)
		{
			if (IsInstanceValid(miniBoss) && !miniBoss.IsQueuedForDeletion())
			{
				allDead = false;
				break;
			}
		}

		if (allDead)
		{
			GD.Print("All mini bosses defeated — main boss defeated!");
			_phase2ShootTimer.Stop();
			//Trigger the main boss death sequence
			Die();
		}
	}

	public override void TakeDamage(float damage)
	{
		//During phase 2 the main boss is hidden and invulnerable
		//Damage is handled by mini bosses instead
		if (_isPhase2) return;
		base.TakeDamage(damage);
	}

	public override async void Die()
	{
		//If phase 2 hasn't started yet, trigger it at half health instead of dying
		if (!_isPhase2 && _health <= MaxHealth / 2f)
		{
			EnterPhase2();
			return;
		}

		GD.Print("Boss defeated");

		var explosionScene = GD.Load<PackedScene>("res://scenes/Effects/BossExplosion.tscn");
		var explosion = explosionScene.Instantiate<Node2D>();
		explosion.GlobalPosition = GlobalPosition;
		GetParent().AddChild(explosion);

		//Make boss disappear during explosion
		Visible = false;
		SetProcess(false);
		SetPhysicsProcess(false);

		await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);

		var gameController = GetNodeOrNull<GameController>("/root/main/GameController");
		if (gameController != null)
		{
			gameController.ReturnToMenu();
		}
		else
		{
			GD.Print("GameController not found");
		}

		QueueFree();
	}
}
