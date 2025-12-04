using Godot;
using System;

public partial class Main : Node
{
	[Export]
	public PackedScene SpiderScene {get; set;}
	[Export] 

	private int _score;


	public void ScorePoint()
	{
		_score += 10;
	}
	public void GameOver()
	{
		GetNode<Timer>("SpiderTimer").Stop();
		GetNode<Timer>("ScoreTimer").Stop();

		// UI method being called
		GetNode<BasicUi>("BasicUI").ShowGameOver();
	}

	public void NewGame()
	{
		// Note that for calling Godot-provided methods with strings,
		// we have to use the original Godot snake_case name.
		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

		_score = 0;

		//find the fighter node and assign it a start position

		var fighter = GetNode<Fighter>("Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);

		// Start the game
		GetNode<Timer>("StartTimer").Start();

		// UI hookup
		var hud = GetNode<BasicUi>("BasicUI");
		hud.UpdateScore(_score);
		hud.ShowMessage("Get Ready!");
	}

	private void OnStartTimerTimeout()
	{
		GetNode<Timer>("SpiderTimer").Start();
	}

	private void OnSpiderDeath()
	{
		// Currently using this signal to update the score when a spider dies
		_score += 10;
		GetNode<BasicUi>("BasicUI").UpdateScore(_score);
	}
// We also specified this function name in PascalCase in the editor's connection window.
	private void OnSpiderTimerTimeout()
	{
		// Create a new instance of the spider scene.
		SpiderOrange spider = SpiderScene.Instantiate<SpiderOrange>();

		// Choose a random location on Path2D.
		var spiderSpawnLocation = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		// These lines not needed Immediately, but could be used to have spiders face towards tower in future
		// float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;
		// direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		// spider.Rotation = direction;

		spider.Position = spiderSpawnLocation.Position;

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);
	}


}
