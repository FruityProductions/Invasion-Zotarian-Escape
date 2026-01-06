using Godot;
using System;


/*We are using timers in the main scene. These timers are not saved in scenes folder. is this an issue?*/
// Not an issue. Timers in main are useful for staging. Eventually, they'll belong to level scenes.

public partial class Main : Node
{
	[Export]
	public PackedScene SpiderScene {get; set;}
	
	[Export]
	public PackedScene SpiderScenePurple { get; set; }
	
	[Export]
	public int SpiderScoreAmount {get; set;} = 25;

	private int _score;
	
	//3 waves per level
	private int _currentWave;
	
	private float _waveSpawnDuration = 10f;
	//*******************************************Readu****************************************************************/
public override void _Ready()
{
	var tower = GetNode<TowerShip1>("TowerShip1");
	tower.GameOverTrigger += GameOver;
	
	var waveTimer = GetNode<Timer>("LevelRoot/WaveTimer");
	waveTimer.Timeout += OnWaveTimerTimeout;
}

//*********************************************ScorePoint****************************************************************/
	public void ScorePoint()
	{
		_score += 10;
	}
	
//**/*******************************************Game Over****************************************************************/
	public void GameOver()
	{
		var menuMusic = GetNode<AudioStreamPlayer2D>("MenuMusic");
		menuMusic.Play();

		var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");
		fightMusic.Stop();

		// Stop all timers in scene
		GetNode<Timer>("LevelRoot/SpiderTimer").Stop();
		GetNode<Timer>("LevelRoot/DifficultyTimer").Stop();

		// UI method being called
		GetNode<BasicUi>("BasicUI").ShowGameOver();

		// On game over, fighter explodes
		Fighter fighter = GetNode<Fighter>("Fighter");
		fighter.SpawnExplosion();
		fighter.Hide();
		// prevents shoot input in fighter class
		fighter.Started = false;

		GetTree().CallGroup("Spiders", Node.MethodName.QueueFree);

	}
	
//**/*******************************************New Game****************************************************************/
	public void NewGame()
	{
		//start spider spawn timer
		GetNode<Timer>("LevelRoot/SpiderTimer").WaitTime = 1;
		GetNode<Timer>("LevelRoot/DifficultyTimer").Start();


		var menuMusic = GetNode<AudioStreamPlayer2D>("MenuMusic");
		menuMusic.Stop();

		var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");
		fightMusic.Play();


		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

		TowerShip1 tower = GetNode<TowerShip1>("TowerShip1");
		//show the tower after game is started
		tower.Show();
		GetTree().CreateTimer(0.1).Timeout += () => {
		if (tower.Weapon != null && tower.Weapon.HasMethod("StartFiring"))
		{
			tower.Weapon.Call("StartFiring");
		}
		};
		//set current health
		tower.currentHealth = 500;
		//set max health
		tower.MaxHealth = 500;

		_score = 0;
		//Reset wave counter
		_currentWave = 0;

		//find the fighter node and assign it a start position
		var fighter = GetNode<Fighter>("Fighter");

		var startPosition = GetNode<Marker2D>("LevelRoot/StartPosition");
		fighter.Start(startPosition.Position);

		// Start the OnStartTimerTimeout() method after "StartTimer" timesout
		GetNode<Timer>("LevelRoot/StartTimer").Start();

		// UI hookup
		var hud = GetNode<BasicUi>("BasicUI");
		hud.UpdateScore(_score);
		hud.ShowMessage("Get Ready!");
	}
//*//////////////////////////////////////// Private Methods /////////////////////////////////////////////////////////*/

//**/*******************************************OnSpiderDeath****************************************************************/
	private void OnSpiderDeath()
	{
		//add score from the amount set in SpiderScoreAmount
		_score += SpiderScoreAmount;
		//Update score on BasicUI
		GetNode<BasicUi>("BasicUI").UpdateScore(_score);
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
	GetNode<BasicUi>("BasicUI").ShowMessage($"Wave {waveNumber}!");
	GD.Print($"Starting Wave {waveNumber}");
	
	// Reset spawn timer
	GetNode<Timer>("LevelRoot/SpiderTimer").WaitTime = 1.0f;
	GetNode<Timer>("LevelRoot/SpiderTimer").Start();
	
	// Set how long this wave lasts
	var waveTimer = GetNode<Timer>("LevelRoot/WaveTimer");
	//Set timer to _waveSpawnDuration variable
	waveTimer.WaitTime = _waveSpawnDuration;
	//Start the timer
	waveTimer.Start();
}
//*******************************************OnWaveTimerTimeout****************************************************************/
	private void OnWaveTimerTimeout()
	{
		// Stop spawning enemies
		GetNode<Timer>("LevelRoot/SpiderTimer").Stop();
		
		// Check if there are more waves
		if (_currentWave < 3)
		{
			// Start break timer (reuse WaveTimer). This creates 5 second break between waves
			var waveTimer = GetNode<Timer>("LevelRoot/WaveTimer");
			waveTimer.WaitTime = 5f; // 5 second break
			waveTimer.Start();
			//Switch to Break timer
			waveTimer.Timeout -= OnWaveTimerTimeout;
			waveTimer.Timeout += OnBreakTimerTimeout; 
		}
		else
		{
			// All 3 waves complete
			GetNode<BasicUi>("BasicUI").ShowMessage("Victory!");
			GD.Print("All waves complete!");
			var gameController = GetNode<GameController>("GameController");
			//Call GameController's LoadNextLevel() method
			gameController.LoadNextLevel();
			
			//Start GamePlay on new level
			NewGame();
		}
	}
	
	//*******************************************OnBreakTimerTimeout****************************************************************/
	private void OnBreakTimerTimeout()
	{
		// Switch back to wave timer
		var waveTimer = GetNode<Timer>("LevelRoot/WaveTimer");
		waveTimer.Timeout -= OnBreakTimerTimeout;
		waveTimer.Timeout += OnWaveTimerTimeout;
		
		// Start next wave
		StartWave(_currentWave + 1);
	}
	
	//*******************************************OnDifficultyTimerTimeout****************************************************************/
	private void OnDifficultyTimerTimerout()
	{
		//Get timer node that triggers spiders to spawn on timeout
		var spiderTimer = GetNode<Timer>("LevelRoot/SpiderTimer");
		//decrease timer to create more timeout for more spawning
		spiderTimer.WaitTime -= 0.11;
		
		//set the maximum amount of spiders to spawn during spawn cycle
		if (spiderTimer.WaitTime <= 0.15)
		{
			spiderTimer.WaitTime = 0.15;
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
		var spiderSpawnLocation = GetNode<PathFollow2D>("LevelRoot/SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);
		//Call signal from SpiderOrange or SpiderPurple 
		spider.Connect("SpiderDeathPoint", Callable.From(OnSpiderDeath));
	}

	// ////////////////////////////////////// MUSIC LOOP FUNCTIONS /////////////////////////////////////////////////////
	
	//**/*******************************************OnMenuMusicFinished****************************************************************/
	private void OnMenuMusicFinished()
	{
		var music = GetNode<AudioStreamPlayer2D>("MenuMusic");
		music.Play();
	}
		private void OnFightMusicFinished()
	{
		var music = GetNode<AudioStreamPlayer2D>("FightMusic");
		music.Play();
	}

}
