using Godot;
using System;

public partial class LevelSpider : Node
{
	
	public PackedScene SpiderSceneOrange { get; set; }

	
	public PackedScene SpiderScenePurple { get; set; }

	private Timer _spiderTimer;
	//Keep track of the current wave
	private int _currentWave;

	//_waveSpawnDuration sets how long each wave will last
	private float _waveSpawnDuration = 45f;
	private float _startingSpeed;

	public override void _Ready()
	{
		SpiderScenePurple = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderPurple.tscn");
		SpiderSceneOrange = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderOrange.tscn");
		// Connect all timers
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.Timeout += OnWaveTimerTimeout;

		//Delays the start of wave 1
		var startTimer = GetNode<Timer>("StartTimer");
		startTimer.Timeout += OnStartTimerTimeout;

		//Sets time between spiders spawning. Every timeout spawns 1 spider
		var spiderTimer = GetNode<Timer>("SpiderTimer");
		spiderTimer.Timeout += OnSpiderTimerTimeout;

		//DifficultyTimer every timeout reduces spiderTimer wait time so spawns get faster throughout the wave
		var difficultyTimer = GetNode<Timer>("DifficultyTimer");
		difficultyTimer.Timeout += OnDifficultyTimerTimeout;

		// Stop menu music and play fight song. 
		var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		menuMusic.Stop();

		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
		fightMusic.Play();

		//get towership node and display on screen 
		TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
		tower.Show();

		//Set current health and max health
		tower.currentHealth = 500;
		tower.MaxHealth = 500;

		_currentWave = 0;

		//set fighter to start position
		var fighter = GetNode<Fighter>("/root/main/Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);

		//start the start timer 
		startTimer.Start();

		var hud = GetNode<BasicUi>("/root/main/BasicUI");
	}

	////**/*******************************************OnSpiderDeath****************************************************************/
	private void OnSpiderDeath()
	{
	}

	//**/*******************************************OnStartTimerTimeout****************************************************************/
	private void OnStartTimerTimeout()
	{
		//Start timer finished. Begin first wave
		StartWave(1);
	}

	//**/*******************************************Start Wave****************************************************************/


	private void StartWave(int waveNumber)
	{
		//float _startingSpeed = 1f;
		//set current wave to first or next number
		_currentWave = waveNumber;
		if (_currentWave == 1)
		{
			_startingSpeed = 3f;
		}

		/*This makes spiders start slow */
		////decrease spider timer per wave
		//float baseSpawnTime = 2.5f;
		//float decreasePerWave = 0.4f; 
		//float startingSpeed = baseSpawnTime - (waveNumber - 1) * decreasePerWave;

		// Reset spawn timer to starting speed for this wave. Spider timer is time between spawns. This should increase every wave
		GetNode<Timer>("SpiderTimer").WaitTime = _startingSpeed;
		GetNode<Timer>("SpiderTimer").Start();

		// Start difficulty timer (makes spawns faster during wave)
		var difficultyTimer = GetNode<Timer>("DifficultyTimer");
		difficultyTimer.Start();

		// Set how long this wave lasts
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.WaitTime = _waveSpawnDuration;
		waveTimer.Start();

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

	//*******************************************OnWaveTimerTimeout****************************************************************/
	private void OnWaveTimerTimeout()
	{
		// Stop spawning enemies
		GetNode<Timer>("SpiderTimer").Stop();

		GetNode<Timer>("DifficultyTimer").Stop();

		// Check if there are more waves
		if (_currentWave < 3)
		{
			// Start break timer (reuse WaveTimer). This creates 2 second break between waves
			var waveTimer = GetNode<Timer>("WaveTimer");
			waveTimer.WaitTime = 2f; // 2 second break
			waveTimer.Start();
			//Switch to Break timer
			waveTimer.Timeout -= OnWaveTimerTimeout;
			waveTimer.Timeout += OnBreakTimerTimeout;
		}
		else
		{
			// All 3 waves complete
			GetNode<BasicUi>("/root/main/BasicUI").ShowMessage("Victory!");
			var gameController = GetNode<GameController>("/root/main/GameController");
			//Call GameController's LoadNextLevel() method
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
	private void OnDifficultyTimerTimeout()
	{
		//Get timer node that triggers spiders to spawn on timeout
		var spiderTimer = GetNode<Timer>("SpiderTimer");
		//decrease timer to create more timeout for more spawning (slower ramp-up)
		spiderTimer.WaitTime -= 0.05f;

		if (spiderTimer.WaitTime <= 0.8f)//Maximum .8 seconds between spawns
		{
			spiderTimer.WaitTime = 0.8f;
		}
	}

	//*/*******************************************OnSpiderTimerTimeout****************************************************************/
	private void OnSpiderTimerTimeout()
	{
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

		// Choose a random location on Path2D.
		var spiderSpawnLocation = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);
		//Call signal from SpiderOrange or SpiderPurple 
		spider.Connect("SpiderDeathPoint", Callable.From(OnSpiderDeath));
	}
}
