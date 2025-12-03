using Godot;
using System;

public partial class Main : Node
{
	[Export]
	public PackedScene SpiderScene {get; set;}
	[Export] 

	private int _score;
	public override void _Ready()
	{
		NewGame();
	}

	public void ScorePoint()
	{
		_score += 10;
	}
	public void GameOver()
	{
		GetNode<Timer>("SpiderTimer").Stop();
		GetNode<Timer>("ScoreTimer").Stop();

		GetNode<BasicUi>("BasicUI").ShowGameOver();
	}

	public void NewGame()
	{
		// Note that for calling Godot-provided methods with strings,
		// we have to use the original Godot snake_case name.
		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);

		_score = 0;

		//fighter.Start(startPosition.Position);

		GetNode<Timer>("StartTimer").Start();

		var hud = GetNode<BasicUi>("BasicUI");
		hud.UpdateScore(_score);
		hud.ShowMessage("Get Ready!");
	}

	private void OnScoreTimerTimeout()
	{
		_score += 1;
		GetNode<BasicUi>("BasicUI").UpdateScore(_score);
	}

	private void OnStartTimerTimeout()
	{
		GetNode<Timer>("SpiderTimer").Start();
	}

// We also specified this function name in PascalCase in the editor's connection window.
		private void OnSpiderTimerTimeout()
	{
		// Create a new instance of the spider scene.
		SpiderOrange spider = SpiderScene.Instantiate<SpiderOrange>();

		// Choose a random location on Path2D.
		var spiderSpawnLocation = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;
	
		spider.Position = spiderSpawnLocation.Position;

		// Add some randomness to the direction.
		direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		spider.Rotation = direction;
		// Set the spider's direction perpendicular to the path direction.
		//float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the mob by adding it to the Main scene.
		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);
	}
}
