using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class Main : Node
{
	[Export]
<<<<<<< Updated upstream
<<<<<<< Updated upstream
<<<<<<< Updated upstream
	public PackedScene Enemy1;
	[Export] 
	public PackedScene Enemy2;
=======
	public PackedScene SpiderScene {get; set;}
	private int _score;
>>>>>>> Stashed changes
=======
	public PackedScene SpiderScene {get; set;}
	private int _score;
>>>>>>> Stashed changes
=======
	public PackedScene SpiderScene {get; set;}
	private int _score;
>>>>>>> Stashed changes

	public override void _Ready()
	{

	}

	public void ScorePoint()
	{
		_score += 10;
	}
	public void GameOver()
	{
		GetNode<Timer>("SpiderTimer").Stop();
		GetNode<Timer>("ScoreTimer").Stop();
	}

	public void NewGame()
	{
		_score = 0;

		var fighter = GetNode<Fighter>("Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		//fighter.Start(startPosition.Position);

		GetNode<Timer>("StartTimer").Start();
	}

	private void OnStartTimerTimeout()
	{
		GetNode<Timer>("SpiderTimer").Start();
	}



	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnSpiderTimerTimeout()
	{
		float random = GD.Randf();
		PackedScene enemyToSpawn;
		
		if(random < .5f)
		{
			enemyToSpawn = Enemy1;
		}
		else{
			enemyToSpawn = Enemy2;
		}
		// Create a new instance of the spider scene.
		
		//SpiderOrange spider = SpiderScene.Instantiate<SpiderOrange>(); Changed this line to use enemyToSpawn instead of SpiderOrange
		Node2D spider = enemyToSpawn.Instantiate<Node2D>();

		// Choose a random location on Path2D.
		var spiderSpawnLocation = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		// Set the spider's direction perpendicular to the path direction.
		//float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);
	}
}
