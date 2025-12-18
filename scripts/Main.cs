using Godot;
using System;


/*We are using timers in the main scene. These timers are not saved in scenes folder. is this an issue?*/


public partial class Main : Node
{
	[Export]
	public PackedScene SpiderScene {get; set;}
	[Export]
	public PackedScene SpiderScenePurple { get; set; }
	[Export]
	public int SpiderScoreAmount {get; set;} = 25;

	private int _score;

public override void _Ready()
{
	var tower = GetNode<TowerShip1>("TowerShip1");
	tower.GameOverTrigger += GameOver;
}

	public void ScorePoint()
	{
		_score += 10;
	}

	public void GameOver()
	{
		var menuMusic = GetNode<AudioStreamPlayer2D>("MenuMusic");
		menuMusic.Play();

		var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");
		fightMusic.Stop();

		// Stop all timers in scene
		GetNode<Timer>("SpiderTimer").Stop();
		GetNode<Timer>("DifficultyTimer").Stop();

		// UI method being called
		GetNode<BasicUi>("BasicUI").ShowGameOver();

		// On game over, fighter explodes
		Fighter fighter = GetNode<Fighter>("Fighter");
		fighter.SpawnExplosion();
		fighter.Hide();

		GetTree().CallGroup("Spiders", Node.MethodName.QueueFree);
	}

	public void NewGame()
	{
		// Note that for calling Godot-provided methods with strings,
		// we have to use the original Godot snake_case name.
		// Remove the remaining enemies from previous game from the scene
		GetNode<Timer>("SpiderTimer").WaitTime = 1;
		GetNode<Timer>("DifficultyTimer").Start();


		var menuMusic = GetNode<AudioStreamPlayer2D>("MenuMusic");
		menuMusic.Stop();

		var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");
		fightMusic.Play();


		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

		TowerShip1 tower = GetNode<TowerShip1>("TowerShip1");
		tower.Show();
		tower.currentHealth = 500;
		tower.MaxHealth = 500;
		tower.StartFiring();

		_score = 0;

		//find the fighter node and assign it a start position

		var fighter = GetNode<Fighter>("Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);

		// Start the OnStartTimerTimeout() method after "StartTimer" timesout
		GetNode<Timer>("StartTimer").Start();

		// UI hookup
		var hud = GetNode<BasicUi>("BasicUI");
		hud.UpdateScore(_score);
		hud.ShowMessage("Get Ready!");
		
		//GD.Print("NewGame method hit");
	}

	private void OnSpiderDeath()
	{
		// Currently using this signal to update the score when a spider dies
		_score += SpiderScoreAmount;
		GetNode<BasicUi>("BasicUI").UpdateScore(_score);
	}
	private void OnStartTimerTimeout()
	{
		GetNode<Timer>("SpiderTimer").Start();
	}

	private void OnDifficultyTimerTimerout()
	{
		var spiderTimer = GetNode<Timer>("SpiderTimer");

		spiderTimer.WaitTime -= 0.11;

		if (spiderTimer.WaitTime <= 0.15)
		{
			spiderTimer.WaitTime = 0.15;
		}
	}

// We also specified this function name in PascalCase in the editor's connection window.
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

		// These lines not needed Immediately, but could be used to have spiders face towards tower in future
		// float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;
		// direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		// spider.Rotation = direction;

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);

		// Make the instance's SpiderDeath method callable from OnSpiderDeath in Main. This allows for points to be tracked
		//Need to add if/else for purple/orange signal
		//spider.Connect(SpiderOrange.SignalName.SpiderDeathPoint, Callable.From(OnSpiderDeath));
	}

	// ////////////////////////////////////// MUSIC LOOP FUNCTIONS /////////////////////////////////////////////////////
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
