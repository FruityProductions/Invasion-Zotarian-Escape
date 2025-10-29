using Godot;
using System;

public partial class spider_purple : Node2D
{
	[Export] 
	public float speed = 150f; // base speed
	private Node2D player;
	
	public override void _Ready()
	{
		player = GetTree().CurrentScene.GetNode<Node2D>("tower_ship_1");
		if (player == null)
			GD.Print("Player node not found!");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		if (player == null)
			return;
		
		Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		
		// Use GlobalPosition for movement
		GlobalPosition += direction * speed * (float)delta;
	}
}
