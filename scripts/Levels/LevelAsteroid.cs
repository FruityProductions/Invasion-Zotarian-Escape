using Godot;
using System;

public partial class LevelAsteroid : Node
{
	[Export]
	public PackedScene AsteroidScene {get; set;}
	
	[Export]
	public PackedScene EnemyScene { get; set; }
	

	private int _XP;
	
	//3 waves per level
	private int _currentWave;
	
	private float _waveSpawnDuration = 10f;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
{
	// Level02 children
	var waveTimer = GetNode<Timer>("WaveTimer");
	waveTimer.Timeout += OnWaveTimerTimeout;

	var startTimer = GetNode<Timer>("StartTimer");
	startTimer.Timeout += OnStartTimerTimeout;

	var asteroidTimer = GetNode<Timer>("AsteroidTimer");
	asteroidTimer.Timeout += OnAsteroidTimerTimeout;        

	var difficultyTimer = GetNode<Timer>("DifficultyTimer");
	difficultyTimer.Timeout += OnDifficultyTimerTimerout;    
	difficultyTimer.Start();

	// Nodes that live in main (scene root is "main")
	var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
	fightMusic.Play();

	GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

	TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
	tower.Show();
	GetTree().CreateTimer(0.1).Timeout += () =>
	{
		if (tower.Weapon != null && tower.Weapon.HasMethod("StartFiring"))
			tower.Weapon.Call("StartFiring");
	};

	_currentWave = 0;

	var fighter = GetNode<Fighter>("/root/main/Fighter");
	var startPosition = GetNode<Marker2D>("StartPosition");   
	fighter.Start(startPosition.Position);

	GetNode<Timer>("StartTimer").Start();                     

	var hud = GetNode<BasicUi>("/root/main/BasicUI");
	hud.UpdateXP(_XP);
	hud.ShowMessage("Get Ready!");
}

		

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	//**/*******************************************Game Over****************************************************************/
	public void GameOver()
{
	var menuMusic = GetNode<AudioStreamPlayer2D>("/root/main/MenuMusic");
	menuMusic.Play();

	var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
	fightMusic.Stop();

	GetNode<Timer>("AsteroidTimer").Stop();
	GetNode<Timer>("DifficultyTimer").Stop();

	var hud = GetNode<BasicUi>("/root/main/BasicUI");
	hud.ShowGameOver();

	Fighter fighter = GetNode<Fighter>("/root/main/Fighter");
	fighter.SpawnExplosion();
	fighter.Hide();
	fighter.Started = false;

	GetTree().CallGroup("Spiders", Node.MethodName.QueueFree);
}

// **************************************** Start Timer **********************************************************************/
	private void OnStartTimerTimeout()
	{
		//Start first wave
		StartWave(1);
	}

		//**/*******************************************Start Wave****************************************************************/
	private void StartWave(int waveNumber)
	{
		//set current wave to first or next number
		_currentWave = waveNumber;

		// Show wave message
		GetNode<BasicUi>("/root/main/BasicUI").ShowMessage($"Wave {waveNumber}!");
		GD.Print($"Starting Wave {waveNumber}");
		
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
	// Stop spawning asteroids
	GetNode<Timer>("AsteroidTimer").Stop();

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
		GD.Print("All waves complete!");
		var gameController = GetNode<GameController>("/root/main/GameController");
		gameController.LoadNextLevel();
	}
}


	
	//*******************************************OnBreakTimerTimeout****************************************************************/
	private void OnBreakTimerTimeout()
	{
		// Switch back to wave timer
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.Timeout -= OnBreakTimerTimeout;
		waveTimer.Timeout += OnWaveTimerTimeout;
		
		// Start next wave
		StartWave(_currentWave + 1);
	}
	
	//*******************************************OnDifficultyTimerTimeout****************************************************************/
private void OnDifficultyTimerTimerout()
{
	var asteroidTimer = GetNode<Timer>("AsteroidTimer");
	asteroidTimer.WaitTime -= 0.11;

	if (asteroidTimer.WaitTime <= 0.15)
		asteroidTimer.WaitTime = 0.15;
}


//*/*******************************************OnSpiderTimerTimeout****************************************************************/

	private void OnAsteroidTimerTimeout()
	{
		Node2D asteroid = AsteroidScene.Instantiate<Asteroid>();

		var asteroidSpawnLocation = GetNode<PathFollow2D>("AsteroidPath/AsteroidSpawnLocation");
		asteroidSpawnLocation.ProgressRatio = GD.Randf();

		asteroid.Position = asteroidSpawnLocation.Position;

		AddChild(asteroid);
		asteroid.Connect("AsteroidDeathPoint", Callable.From(OnAsteroidDestroyed));
	}

	public void OnAsteroidDestroyed()
	{
		
	}
}
