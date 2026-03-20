using Godot;
using System;

public partial class LevelSpaceship : Node
{

	public PackedScene EnemySceneA { get; set; }
	public PackedScene EnemySceneB { get; set; }

	private int _currentWave;
	private float _waveSpawnDuration = 45f;

	public override void _Ready()
	{
		EnemySceneA = GD.Load<PackedScene>("res://scenes/Characters/Enemies/EnemySpaceshipOrange.tscn");
		EnemySceneB = GD.Load<PackedScene>("res://scenes/Characters/Enemies/EnemySpaceshipPurple.tscn");
		// Connect all timers
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.Timeout += OnWaveTimerTimeout;

		var startTimer = GetNode<Timer>("StartTimer");
		startTimer.Timeout += OnStartTimerTimeout;

		var enemyTimer = GetNode<Timer>("EnemyTimer"); 
		enemyTimer.Timeout += OnEnemyTimerTimeout;

		var difficultyTimer = GetNode<Timer>("DifficultyTimer");
		difficultyTimer.Timeout += OnDifficultyTimerTimeout;

		// Setup persistent objects from main scene
		//GetNode<AudioStreamPlayer>("/root/main/MenuMusic").Stop();
		GetNode<AudioStreamPlayer2D>("/root/main/FightMusic").Play();

		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

		TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
		tower.Show();

		GetTree().CreateTimer(0.1).Timeout += () =>
		{
			if (tower.Weapon != null && tower.Weapon.HasMethod("StartFiring"))
				tower.Weapon.Call("StartFiring");
		};

		tower.currentHealth = 500;
		tower.MaxHealth = 500;

		_currentWave = 0;

		var fighter = GetNode<Fighter>("/root/main/Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);

		startTimer.Start();

		var hud = GetNode<BasicUi>("/root/main/BasicUI");
	}

	private void OnEnemyDeath()
	{
		// Optional: wave scoring, etc.
	}

	private void OnStartTimerTimeout()
	{
		StartWave(1);
	}

	private void StartWave(int waveNumber)
	{
		_currentWave = waveNumber;

		GetNode<BasicUi>("/root/main/BasicUI").ShowMessage($"Wave {waveNumber}!");

		float startingSpeed = 2.5f - (waveNumber - 1) * 0.4f;
		if (startingSpeed < 0.8f) startingSpeed = 0.8f;

		var enemyTimer = GetNode<Timer>("SpiderTimer"); // keep node name
		enemyTimer.WaitTime = startingSpeed;
		enemyTimer.Start();

		GetNode<Timer>("DifficultyTimer").Start();

		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.WaitTime = _waveSpawnDuration;
		waveTimer.Start();
	}

	private void OnWaveTimerTimeout()
	{
		GetNode<Timer>("SpiderTimer").Stop();
		GetNode<Timer>("DifficultyTimer").Stop();

		if (_currentWave < 3)
		{
			var waveTimer = GetNode<Timer>("WaveTimer");
			waveTimer.WaitTime = 5f;
			waveTimer.Start();

			waveTimer.Timeout -= OnWaveTimerTimeout;
			waveTimer.Timeout += OnBreakTimerTimeout;
		}
		else
		{
			GetNode<BasicUi>("/root/main/BasicUI").ShowMessage("Victory!");

			var gameController = GetNode<GameController>("/root/main/GameController");
			gameController.LoadNextLevel();
		}
	}
	public void GameOver()
	{
		var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		menuMusic.Play();

		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
		fightMusic.Stop();

		GetNode<Timer>("SpiderTimer").Stop();
		GetNode<Timer>("DifficultyTimer").Stop();
		GetNode<Timer>("WaveTimer").Stop();
		_currentWave = 0;

		Fighter fighter = GetNode<Fighter>("/root/main/Fighter");
		fighter.SpawnExplosion();
		fighter.Hide();
		fighter.Started = false;

		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

	}

	private void OnBreakTimerTimeout()
	{
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.Timeout -= OnBreakTimerTimeout;
		waveTimer.Timeout += OnWaveTimerTimeout;

		StartWave(_currentWave + 1);
	}

	private void OnDifficultyTimerTimeout()
	{
		var enemyTimer = GetNode<Timer>("SpiderTimer");
		enemyTimer.WaitTime -= 0.05f;

		if (enemyTimer.WaitTime <= 0.6f)
			enemyTimer.WaitTime = 0.6f;
	}

	private void OnEnemyTimerTimeout()
	{
		if (EnemySceneA == null || EnemySceneB == null)
		{
			GD.PrintErr("ERROR: EnemySceneA / EnemySceneB not assigned in the LevelSpaceship inspector.");
			return;
		}

		bool spawnB = GD.Randf() > 0.5f;

		// No generic casts: avoids InvalidCastException entirely
		Node2D enemy = (spawnB ? EnemySceneB : EnemySceneA).Instantiate<Node2D>();

		var spawn = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation"); // keep path names
		spawn.ProgressRatio = GD.Randf();

		enemy.Position = spawn.Position;

		AddChild(enemy);

		// Optional: connect a death signal if your new enemy scenes emit it.
		// Replace "EnemyDeathPoint" with your actual signal name, or delete this block.
		if (enemy.HasSignal("EnemyDeathPoint"))
		{
			enemy.Connect("EnemyDeathPoint", Callable.From(OnEnemyDeath));
		}
	}
}
