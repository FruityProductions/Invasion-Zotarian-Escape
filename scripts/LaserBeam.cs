using Godot;
using System;

public partial class LaserBeam : Area2D
{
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
		//if area entered is spiders, call Die() method
		if (area.IsInGroup("Spiders"))
		{
			//set _hasHit to true because we successfully targeted one enemy
			_hasHit = true;
			//spider's die() method
			area.TakeDamage(Health);
			//destroy laser
			QueueFree();
			return;
		}
	}
	
}
