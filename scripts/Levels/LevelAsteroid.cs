using Godot;
using System;

public partial class LevelAsteroid : Node
{
	
	public PackedScene AsteroidScene {get; set;}
	//3 waves per level
	private int _currentWave;
	//Time between asteroid spawns at start of wave 1
	private float _waveSpawnDuration = 10f;
	private Timer _asteroidTimer;
	private Timer _waveTimer;
	private Timer _difficultyTimer;
	public override void _Ready()
	{
		// Cache timers
		_asteroidTimer = GetNode<Timer>("AsteroidTimer");
		_waveTimer = GetNode<Timer>("WaveTimer");
		_difficultyTimer = GetNode<Timer>("DifficultyTimer");

		// Connect signals (ONLY once)
		_waveTimer.Timeout += OnWaveTimerTimeout;
		_asteroidTimer.Timeout += OnAsteroidTimerTimeout;
		_difficultyTimer.Timeout += OnDifficultyTimerTimerout;

		// Start difficulty scaling
		_difficultyTimer.Start();

		// Load asteroid scene
		AsteroidScene = GD.Load<PackedScene>("res://scenes/Characters/Enemies/Asteroid.tscn");

		// Play fight music safely
		var fightMusic = GetNodeOrNull<AudioStreamPlayer2D>("/root/main/FightMusic");
		fightMusic?.Play();

		// Clear any leftover enemies
		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

		// Setup tower
		var tower = GetNode<TowerShip1>("/root/main/TowerShip1");
		tower.Show();
		tower.GameOver += GameOver;

		// Start tower firing (slight delay to ensure weapon exists)
		GetTree().CreateTimer(0.1).Timeout += () =>
		{
			if (tower.Weapon != null && tower.Weapon.HasMethod("StartFiring"))
				tower.Weapon.Call("StartFiring");
		};

		// Reset wave state
		_currentWave = 0;

		// Setup fighter
		var fighter = GetNode<Fighter>("/root/main/Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);

		// Start first wave
		StartWave(1);
	}
	//**/*******************************************Game Over****************************************************************/
	public void GameOver()
{
		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
	fightMusic.Stop();
	
	var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
	menuMusic.Play();

	GetNode<Timer>("AsteroidTimer").Stop();
	GetNode<Timer>("DifficultyTimer").Stop();
	GetNode<Timer>("WaveTimer").Stop();
	_currentWave = 0;


	Fighter fighter = GetNode<Fighter>("/root/main/Fighter");
	fighter.SpawnExplosion();
	fighter.Hide();
	fighter.Started = false;

	GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);
	
}

		//**/*******************************************Start Wave****************************************************************/
	private void StartWave(int waveNumber)
	{
		//set current wave to first or next number
		_currentWave = waveNumber;

		// Reset spawn timer
		GetNode<Timer>("AsteroidTimer").WaitTime = 1.0f;
		GetNode<Timer>("AsteroidTimer").Start();
		
		// Set how long this wave lasts
		var waveTimer = GetNode<Timer>("WaveTimer");
		//Set timer to _waveSpawnDuration variable
		waveTimer.WaitTime = _waveSpawnDuration;
		//Start the timer
		waveTimer.Start();
	}
	private void OnWaveTimerTimeout()
	{
		Timer asteroidTimer = GetNode<Timer>("AsteroidTimer");
		asteroidTimer.Stop();
		if (_currentWave < 3)
		{
			StartWave(_currentWave + 1);
		}
		else
		{
			GetNode<BasicUi>("/root/main/BasicUI").ShowMessage("Victory!");
			var gameController = GetNode<GameController>("/root/main/GameController");
			gameController.LoadNextLevel();
		}
	}

	
	//*******************************************OnDifficultyTimerTimeout****************************************************************/
private void OnDifficultyTimerTimerout()
{
	//The timeout gets a little shorter every time until it gets to the cap of  1 asteroid every .15 seconds
	var asteroidTimer = GetNode<Timer>("AsteroidTimer");
	asteroidTimer.WaitTime -= 0.05;

	if (asteroidTimer.WaitTime <= 0.4)
		asteroidTimer.WaitTime = 0.4;
}


//*/*******************************************OnAsteroidTimerTimeout****************************************************************/
//Spawn an asteroid every timeout
	private void OnAsteroidTimerTimeout()
	{
		Node2D asteroid = AsteroidScene.Instantiate<Asteroid>();

		//AsteroidSpawnLocation is somewhere on asteroidPath. Choose a random location on the path to spawn asteroid
		var asteroidSpawnLocation = GetNode<PathFollow2D>("AsteroidPath/AsteroidSpawnLocation");
		//Choose a random spot on the path
		asteroidSpawnLocation.ProgressRatio = GD.Randf();
		//Set position to the spawnlocation's position
		asteroid.Position = asteroidSpawnLocation.Position;
		//Add child to tree
		AddChild(asteroid);
	}
}
