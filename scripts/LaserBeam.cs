using Godot;
using System;

public partial class LaserBeam : Area2D
{
	private bool _hasHit = false;
	public override void _Ready()
	{
		AddToGroup("PlayerLasers");

		// These are needed for Area2D collisions
		Monitoring = true;
		Monitorable = true;

		//use OnAreaEntered Method
		AreaEntered += OnAreaEntered;
	}

	private void OnAreaEntered(Area2D area)
	{
		if(_hasHit) return;
		//if area entered is spiders, call Die() method
		if (area.IsInGroup("Spiders"))
		{
			_hasHit = true;
			area.Call("Die");
			QueueFree();
			return;
		}
	}
}
