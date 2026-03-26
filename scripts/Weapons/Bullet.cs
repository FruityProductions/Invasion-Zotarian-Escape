using Godot;
using System;

public partial class Bullet : RigidBody2D
{
	public virtual float _attackDamage {get; protected set;}

	public override void _Ready()
	{
		AddToGroup("PlayerBullets");
		GD.Print("PlayerBullet collision layer: ", CollisionLayer);
		GD.Print("PlayerBullet collision mask: ", CollisionMask);
		AddToGroup("PlayerBullets");

	}

	public void OnBodyEntered(Node2D body)
	{
		Hide();
	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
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
