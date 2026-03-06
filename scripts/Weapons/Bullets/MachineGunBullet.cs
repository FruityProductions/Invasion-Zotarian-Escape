using Godot;
using System;
using System.Reflection.PortableExecutable;

public partial class MachineGunBullet : Bullet
{
	[Export]public PackedScene BulletExplosionScene;
	public override float _attackDamage {get; protected set;} = Global.Instance.BulDmgMachineFighter;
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

	public void OnHitboxAreaEntered(Area2D area)
	{
		//only damage things that are enemy and don't use bullet explosion
		if (area.IsInGroup("Enemies") && Global.Instance.MachineFighterBulletExplosion == false)
		{
			var enemy = area.GetNode<Enemy>(".");
			//GD.Print("Health Before Damage: " + enemy._health);
			enemy.TakeDamage(_attackDamage);
			QueueFree();
		}

		// if you have the upgrade, do this
		else if (Global.Instance.MachineFighterBulletExplosionRadiusIncrease)
		{
			MachineFighterBulletExplosion explosion = BulletExplosionScene.Instantiate<MachineFighterBulletExplosion>();
			CollisionShape2D radius = explosion.GetNode<CollisionShape2D>("CollisionShape2D");
			radius.Scale = radius.Scale + radius.Scale*0.5f;
			AddChild(explosion); // not currently working for some reason.
		}
		else
		{
			CallDeferred("SpawnBulletExplosion");
		}

	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}

	private void SpawnBulletExplosion()
	{
		MachineFighterBulletExplosion explosion = BulletExplosionScene.Instantiate<MachineFighterBulletExplosion>();
		AddChild(explosion); // not currently workign for some reason
	}
}
