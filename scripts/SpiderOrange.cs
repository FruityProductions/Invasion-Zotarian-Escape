using Godot;
using System;

public partial class SpiderOrange : Area2D
{
	[Export] 
	public float speed = 150f; // base speed
	private Node2D player;

	public override void _Ready()
	{
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");
		AddToGroup("Spiders");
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

		// Destroy if it touches the TowerShip1
		if (body.Name == "TowerShip1")
		{
			GD.Print("SpiderPurple hit the tower!");
			// Call TakeDamage on the tower
			if (body is TowerShip1 tower)
				tower.TakeDamage(tower.SpiderDamage);

			QueueFree();
		}

		// Destroy when hit by a bullet
		if (body.IsInGroup("PlayerBullets"))
		{
			GD.Print("SpiderPurple hit by bullet!");
			body.QueueFree();
			QueueFree();
		}
	}

	public void die()
	{
		QueueFree();
	}
}
