using Godot;
using System;

public partial class LevelAsteroid : Node
{
	
	public PackedScene AsteroidScene {get; set;}
	//3 waves per level
	private int _currentWave;
	//Time between asteroid spawns at start of wave 1
	private float _waveSpawnDuration = 30f;
	private Timer _asteroidTimer;
	private Timer _waveTimer;
	private Timer _difficultyTimer;
	private AudioStreamPlayer2D _fightMusic;
	private AudioStreamPlayer _menuMusic;
	public override void _Ready()
	{
		_fightMusic = GetNodeOrNull<AudioStreamPlayer2D>("/root/main/FightMusic");
		_menuMusic = GetNodeOrNull<AudioStreamPlayer>("/root/main/MenuMusic");
		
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
		_fightMusic.Stop();
		_menuMusic.Play();

		if (GodotObject.IsInstanceValid(_asteroidTimer))
			_asteroidTimer.Stop();

		if (GodotObject.IsInstanceValid(_difficultyTimer))
			_difficultyTimer.Stop();

		if (GodotObject.IsInstanceValid(_waveTimer))
			_waveTimer.Stop();
		_currentWave = 0;

		var fighter = GetNode<Fighter>("/root/main/Fighter");
		fighter.SpawnExplosion();
		fighter.Hide();
		fighter.Started = false;

		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);
	}
	
		//**/*******************************************Start Wave****************************************************************/
	private void StartWave(int waveNumber)
	{
		_currentWave = waveNumber;

		_asteroidTimer.WaitTime = 1.6f;
		_asteroidTimer.Start();

		_difficultyTimer.Stop();   
		_difficultyTimer.Start();  

		_waveTimer.WaitTime = _waveSpawnDuration;
		_waveTimer.Start();

		GD.Print("Starting wave: " + waveNumber);
	}
	private async void OnWaveTimerTimeout()
	{
		GD.Print("WaveTimer triggered. Current wave: " + _currentWave);
		_asteroidTimer.Stop();
		_difficultyTimer.Stop();

		if (_currentWave < 3)
		{
			GD.Print("Next wave...");
			StartWave(_currentWave + 1);
		}
		else
		{
			GD.Print("Victory");

			GetNode<BasicUi>("/root/main/BasicUI").ShowMessage("Victory!");
			// Wait 5 seconds before next level
			await ToSignal(GetTree().CreateTimer(5.0), SceneTreeTimer.SignalName.Timeout);
			var gameController = GetNode<GameController>("/root/main/GameController");
			gameController.LoadNextLevel();
		}
	}

	
	//*******************************************OnDifficultyTimerTimeout****************************************************************/
	private void OnDifficultyTimerTimerout()
	{
		_asteroidTimer.WaitTime -= 0.0125f;

		if (_asteroidTimer.WaitTime <= 0.8f)
			_asteroidTimer.WaitTime = 0.8f;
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
