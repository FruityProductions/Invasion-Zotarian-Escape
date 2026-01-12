using Godot;
using System;

public partial class LevelSpider : Node
{
	[Export]
	public PackedScene SpiderScene {get; set;}
	
	[Export]
	public PackedScene SpiderScenePurple { get; set; }
	
	private int _currentWave;
	private float _waveSpawnDuration = 15f; // Increased for more reasonable waves

	public override void _Ready()
	{
		// Connect all timers
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.Timeout += OnWaveTimerTimeout;
		
		var startTimer = GetNode<Timer>("StartTimer");
		startTimer.Timeout += OnStartTimerTimeout;
		
		var spiderTimer = GetNode<Timer>("SpiderTimer");
		spiderTimer.Timeout += OnSpiderTimerTimeout;
		
		var difficultyTimer = GetNode<Timer>("DifficultyTimer");
		difficultyTimer.Timeout += OnDifficultyTimerTimeout;
		// DON'T start it here - will start in StartWave()
		
		// Setup persistent objects from main scene
		var menuMusic = GetNode<AudioStreamPlayer2D>("/root/main/MenuMusic");
		menuMusic.Stop();
		
		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
		fightMusic.Play();
		
		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);
		
		TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
		tower.Show();
		GetTree().CreateTimer(0.1).Timeout += () =>
		{
			if (tower.Weapon != null && tower.Weapon.HasMethod("StartFiring"))
			{
				tower.Weapon.Call("StartFiring");
			}
		};
		tower.currentHealth = 500;
		tower.MaxHealth = 500;
		
		_currentWave = 0;
		
		var fighter = GetNode<Fighter>("/root/main/Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);
		
		startTimer.Start();
		
		var hud = GetNode<BasicUi>("/root/main/BasicUI");
		hud.UpdateXP(0);
		hud.ShowMessage("Get Ready!");
	}

	//**/*******************************************OnSpiderDeath****************************************************************/
	private void OnSpiderDeath()
	{
	}
	
	//**/*******************************************OnStartTimerTimeout****************************************************************/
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
		
		// Make each wave progressively harder
		float startingSpeed = 2.5f - (waveNumber - 1) * 0.4f; // Wave 1: 2.5s, Wave 2: 2.1s, Wave 3: 1.7s
		if (startingSpeed < 0.8f)
		{
			startingSpeed = 0.8f;
		}
		
		// Reset spawn timer to starting speed for this wave
		GetNode<Timer>("SpiderTimer").WaitTime = startingSpeed;
		GetNode<Timer>("SpiderTimer").Start();
		
		// Start difficulty timer (makes spawns faster during wave)
		var difficultyTimer = GetNode<Timer>("DifficultyTimer");
		difficultyTimer.Start();
		
		// Set how long this wave lasts
		var waveTimer = GetNode<Timer>("WaveTimer");
		waveTimer.WaitTime = _waveSpawnDuration;
		waveTimer.Start();
		
		GD.Print($"Wave {waveNumber} starting speed: {startingSpeed}s");
	}
	
	//*******************************************OnWaveTimerTimeout****************************************************************/
	private void OnWaveTimerTimeout()
	{
		// Stop spawning enemies
		GetNode<Timer>("SpiderTimer").Stop();
		
		// IMPORTANT: Stop difficulty timer during break
		GetNode<Timer>("DifficultyTimer").Stop();
		
		// Check if there are more waves
		if (_currentWave < 3)
		{
			// Start break timer (reuse WaveTimer). This creates 5 second break between waves
			var waveTimer = GetNode<Timer>("WaveTimer");
			waveTimer.WaitTime = 5f; // 5 second break
			waveTimer.Start();
			//Switch to Break timer
			waveTimer.Timeout -= OnWaveTimerTimeout;
			waveTimer.Timeout += OnBreakTimerTimeout; 
		}
		else
		{
			// All 3 waves complete
			GetNode<BasicUi>("/root/main/BasicUI").ShowMessage("Victory!");
			GD.Print("All waves complete!");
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
		spiderTimer.WaitTime -= 0.05f; // Changed from 0.11 to 0.05 for slower ramp
		
		//set the maximum speed of spawns (never gets too crazy)
		if (spiderTimer.WaitTime <= 0.6f) // Changed from 0.15 to 0.6 for more reasonable max speed
		{
			spiderTimer.WaitTime = 0.6f;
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
		if(spawnPurple){
			spider = SpiderScenePurple.Instantiate<SpiderPurple>();
		}
		else
		{
			spider = SpiderScene.Instantiate<SpiderOrange>();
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
