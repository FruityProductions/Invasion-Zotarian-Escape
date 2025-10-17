using Godot;
using System;

public partial class spawn_point : Node2D
{
	// Assign the enemy scene in the Inspector. [Export] allows this to be seen in the inspector, so enemy scenes can be dragged onto the inspector property
	[Export]
	public PackedScene enemy_scene { get; set; }

	// Call this to spawn the enemy at this point
	public void spawn_enemy()
	{
		if (enemy_scene != null)
		{
			// Instantiate the enemy
			Node2D enemy_instance = (Node2D)enemy_scene.Instantiate();

			// Set its position to this spawn point
			enemy_instance.GlobalPosition = GlobalPosition;

			// Add it to the current scene
			GetTree().CurrentScene.AddChild(enemy_instance);
			//Debug print AFTER instantiating
			GD.Print("Spawning enemy at: " + enemy_instance.GlobalPosition);

		}
		else
		{
			GD.Print("No enemy scene assigned!");
		}
	}

	public override void _Ready()
{
	GD.Print("SpawnPoint ready!");

	spawn_enemy();
}

}
