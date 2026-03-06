using Godot;
using System;

public partial class MachineFighterBulletExplosion : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public float _attackDamage {get; protected set;} = Global.Instance.BulDmgMachineFighter;
	public override void _Ready()
	{
		AddToGroup("PlayerBullets");
		QueueFree();
	}

	private void OnHitboxAreaEntered(Area2D area)
	{
		//only damage things that are enemy
		if (area.IsInGroup("Enemies"))
		{
			var enemy = area.GetNode<Enemy>(".");
			//GD.Print("Health Before Damage: " + enemy._health);
			enemy.TakeDamage(_attackDamage);
			QueueFree();
		}

	}
}
