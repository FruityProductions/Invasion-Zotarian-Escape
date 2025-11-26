using Godot;
using System;

public partial class Main : Node
{
	
	[Export]
	public PackedScene SpiderScene {get; set;}
	
	private void OnSpiderTimerTimeout()
	{
		// Create a new instance of the Mob scene.
		SpiderOrange spider = SpiderScene.Instantiate<SpiderOrange>();

		// Choose a random location on Path2D.
		var spiderSpawnLocation = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		// Set the mob's direction perpendicular to the path direction.
		float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;

		// Set the mob's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Add some randomness to the direction.
		direction += (float)GD.RandRange(-Mathf.Pi / 4, Mathf.Pi / 4);
		spider.Rotation = direction;

		// Choose the velocity.
		var velocity = new Vector2((float)GD.RandRange(150.0, 250.0), 0);
		spider.Velocity = velocity.Rotated(direction);

		// Spawn the mob by adding it to the Main scene.
		AddChild(spider);
	}

}
