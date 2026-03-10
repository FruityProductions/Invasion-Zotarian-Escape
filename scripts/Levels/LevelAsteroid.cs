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

	public override void _Ready()
	{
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
		tower.GameOver += GameOver;
		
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
	}

		

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	//**/*******************************************Game Over****************************************************************/
	public void GameOver()
{
		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
	fightMusic.Stop();
	
	GD.Print("GameOverMETHOD HIT");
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
	asteroidTimer.WaitTime -= 0.11;

	if (asteroidTimer.WaitTime <= 0.15)
		asteroidTimer.WaitTime = 0.15;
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
