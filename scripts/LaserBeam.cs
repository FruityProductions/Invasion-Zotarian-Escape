using Godot;
using System;

public partial class LaserBeam : Area2D
{
	[Export]
	public float Damage {get; set;} = 2f;
	//Only spawn one laser
	private bool _hasHit = false;
	public override void _Ready()
	
	{
		AddToGroup("PlayerBullets");

		
		// These are needed for Area2D collisions
		Monitoring = true;
		Monitorable = true;

		AreaEntered += OnAreaEntered;
		
	}
	//Every enemy is in area, so I need to return after one spider is hit
	private void OnAreaEntered(Area2D area)
	{
		//
		if(_hasHit) return;
		if (area.IsInGroup("Enemies"))
		{
			//The "." means current node(self)
			//Enemies inherit from Enemy, so use Enemy data type
			var enemy = area.GetNode<Enemy>(".");
			//Call TakeDamage from Enemy script
			//Enemy script calls Die()
			enemy.TakeDamage(Damage);
			//clear enemy from map
			QueueFree();
		}

		////if area entered is spiders, call Die() method
		//if (area.IsInGroup("Spiders"))
		//{
			////set _hasHit to true because we successfully targeted one enemy
			//_hasHit = true;
			////spider's die() method
			//area.TakeDamage(Damage);
			////destroy laser
			//QueueFree();
			//return;
		//}
	}
	
}
