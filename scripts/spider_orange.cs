using Godot;
using System;

public partial class spider_orange : Node2D
{
	[Export] public float speed = 200f; // base speed
	private Node2D spider;
	
	public override void _Ready()
	{
		
		spider = GetTree().CurrentScene.GetNode<Node2D>("tower_ship_1");
		if (spider == null)
			GD.Print("Player node not found!");
	}
	
	public override void _PhysicsProcess(double delta)//This is called every frame
	{
		if (spider == null)//If spider is null return
			return;
		
		//subtrace our position from player to move toward player
		Vector2 direction = (spider.GlobalPosition - GlobalPosition).Normalized();
		
		// Use GlobalPosition for movement
		GlobalPosition += direction * speed * (float)delta;
	}
}
