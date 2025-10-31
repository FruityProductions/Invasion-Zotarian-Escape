using Godot;
using System;

public partial class spider_purple : CharacterBody2D
{
	[Export] 
	public float speed = 150f; // base speed
	private Node2D player;
	
	//Ready is called every time an enemy is spawned
	public override void _Ready()
	{
		try{
			player = GetTree().CurrentScene.GetNode<Node2D>("tower_ship_1");
			AddToGroup("Enemeis");
		}catch{
			die();
		}
		
	}
	
	
			//The game is still trying to detect player even after player is destroyed. This causes errors after the game is lost.
	public override void _PhysicsProcess(double delta)
	{
		if(player == null)
			return;
		try
		{
			if (player == null || !GodotObject.IsInstanceValid(player)){
				player = null;
				return;
			}
			Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
			Velocity = direction * speed;
			MoveAndSlide();
		}
		catch(Exception ex){
			player = null;
		}

	}
	public void die(){
		QueueFree();
	}
}
