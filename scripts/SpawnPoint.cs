using Godot;
using System;

public partial class SpawnPoint : Node2D
{
	public Node2D player;
	int WAIT_TIME = 5; //wait time constant
	// The enemy scene we want to spawn (assign in the Inspector)
	[Export]
	public PackedScene EnemyScene { get; set; }

	// Godot Timer class to spawn enemies every 5 seconds
	private Timer spawnTimer;
	public override void _Ready()
	{
var tower = GetNodeOrNull<TowerShip1>("../TowerShip1");
if (tower == null)
{
	GD.PrintErr("TowerShip1 not found! Check path or node name.");
	return; // prevent further errors
}

		// Create a new Timer
		spawnTimer = new Timer();
		spawnTimer.WaitTime = WAIT_TIME;   // wait
		spawnTimer.OneShot = false; // repeat forever
		spawnTimer.Autostart = true; // start automatically

		// Call the SpawnEnemy function each time the timer runs out
		spawnTimer.Timeout += SpawnEnemy;

		// Add the timer to the scene so it works
		AddChild(spawnTimer);

		// Spawn one enemy immediately
		SpawnEnemy();
	}

	// Function to create an enemy at this spawn point
	private void SpawnEnemy()
	{
		if (EnemyScene == null)
		{
			GD.Print("No enemy scene assigned!");
			return;
		}

		// Make a new enemy instance
		Node2D enemy = (Node2D)EnemyScene.Instantiate();

		// Put the enemy at the spawn point
		enemy.GlobalPosition = GlobalPosition;

		// Add the enemy to the scene safely
		GetTree().CurrentScene.CallDeferred("add_child", enemy);

		//GD.Print("Enemy spawned at " + GlobalPosition);
	}
}
