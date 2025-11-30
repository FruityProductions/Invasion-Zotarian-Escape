using Godot;
using System;

public partial class Main : Node
{
	[Export]
	public PackedScene SpiderScene;

	public override void _Ready()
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

		// Set the spider's direction perpendicular to the path direction.
		//float direction = spiderSpawnLocation.Rotation + Mathf.Pi / 2;

		// Set the spider's position to a random location.
		spider.Position = spiderSpawnLocation.Position;

		// Spawn the spider by adding it to the Main scene.
		AddChild(spider);
	}
}
