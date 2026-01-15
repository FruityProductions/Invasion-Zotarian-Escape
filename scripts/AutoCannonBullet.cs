using Godot;
using System;

public partial class AutoCannonBullet : Bullet
{
	private float _attackDamage {get; set;} = Global.Instance.BulDmgAuto;
	//public Attack attack;

	public override void _Ready()
	{
		AddToGroup("PlayerBullets");

		// attack = new Attack()
		// {
		// 	AttackDamage = _attackDamage,
		// 	AttackPosition = GlobalPosition
		// };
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
			GD.Print("Health Before Damage: " + enemy.Health);
			enemy.TakeDamage(_attackDamage);
			QueueFree();
		}

	}
}
