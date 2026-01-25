using Godot;
using System;

public partial class LaserBeam : Area2D
{
	[Export]
	public float _attackDamage {get; protected set;} = Global.Instance.BulDmgLaserFighter; // setting the damage equal to the global sheet var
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
			_hasHit = true;
			GD.Print("_hasHit set to true?" + _hasHit);
			SetDeferred("monitoring", false);
			//The "." means current node(self) => This is so good to know!!!! TYSM - Laura
			//Enemies inherit from Enemy, so use Enemy data type
			var enemy = area as Enemy;
			if(enemy != null)
			{
			//Call TakeDamage from Enemy script
			//Enemy script calls Die()
				var parent = GetParent();
				GD.Print("The parent of laser beam is: " + parent.GetType());
				enemy.TakeDamage(_attackDamage);
			}
		}
	}
	
}
