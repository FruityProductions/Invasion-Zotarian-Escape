using Godot;
using System;

public partial class Main : Node
{
	[Export]
	public PackedScene SpiderScene;

	private void OnSpiderTimerTimeout()
	{
		SpiderOrange spider = SpiderScene.Instantiate<SpiderOrange>();

		var spiderSpawnLocation = GetNode<PathFollow2D>("SpiderPath/SpiderSpawnLocation");
		spiderSpawnLocation.ProgressRatio = GD.Randf();

		float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;
	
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
