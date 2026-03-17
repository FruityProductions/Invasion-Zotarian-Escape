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
		else if (area.IsInGroup("Enemies") && Global.Instance.MachineFighterBulletExplosionRadiusIncrease)
		{
			MachineFighterBulletExplosion explosion = BulletExplosionScene.Instantiate<MachineFighterBulletExplosion>();

			explosion.Position = GlobalPosition;
			CallDeferred("SpawnExplosion");
		}
		else
		{
			CallDeferred("QueueFree");
			CallDeferred("SpawnExplosion");
		}
	}

	private void SpawnExplosion()
	{

		MachineFighterBulletExplosion explosion = BulletExplosionScene.Instantiate<MachineFighterBulletExplosion>();

		// If we have the explosion radius upgrade, do it here
		if (Global.Instance.MachineFighterBulletExplosionRadiusIncrease)
		{
			Area2D hitbox = explosion.GetNode<Area2D>("Hitbox");
			CollisionShape2D radius = hitbox.GetNode<CollisionShape2D>("CollisionShape2D");
			radius.Scale = radius.Scale + radius.Scale*0.5f;
		}
		explosion.Position = GlobalPosition;
		GetTree().CurrentScene.AddChild(explosion);
	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}
}
