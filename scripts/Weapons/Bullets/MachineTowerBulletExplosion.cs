using Godot;
using System;

public partial class MachineTowerBulletExplosion : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public float _attackDamage {get; set;} = Global.Instance.BulDmgMachineTower;
	public override void _Ready()
	{
		AddToGroup("PlayerBullets");
		CpuParticles2D explosion = GetNode<CpuParticles2D>("CPUParticles2D");
		explosion.Emitting = true;
	}

	private void OnHitboxAreaEntered(Area2D area)
	{
		//only damage things that are enemy
		if (area.IsInGroup("Enemies"))
		{
			var enemy = area.GetNode<Enemy>(".");
			enemy.TakeDamage(_attackDamage);
			
		}

	}

	private void OnExplosionFinished()
	{
		QueueFree();
	}

}
