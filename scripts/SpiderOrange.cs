using Godot;
using System;

public partial class SpiderOrange : Area2D
{
	[Export]
	public float speed = 150f; // base speed
	private Node2D player;

	public override void _Ready()
	{
		AddToGroup("Spiders");
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");

		// Connect the body_entered signal
		this.BodyEntered += _on_body_entered;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (player == null)
			return;

		// Move manually toward the player
		Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		GlobalPosition += direction * speed * (float)delta;
	}

	private void _on_body_entered(Node body)
	{
		GD.Print("SpiderOrange collided with: ", body.Name);
		GD.Print("Groups: ", string.Join(", ", body.GetGroups()));

		// Destroy when hit by a bullet
		if (body.IsInGroup("PlayerBullets"))
		{
			GD.Print("SpiderOrange hit by bullet!");
			body.QueueFree(); // destroy the bullet
			QueueFree();      // destroy the spider
		}

		// Destroy if it touches the TowerShip1
		if (body.Name == "TowerShip1")
		{
			GD.Print("SpiderOrange hit the tower!");
			// Call TakeDamage on the tower
			if (body is TowerShip1 tower)
				tower.TakeDamage(tower.SpiderDamage);

			QueueFree();
		}
	}
}
 
