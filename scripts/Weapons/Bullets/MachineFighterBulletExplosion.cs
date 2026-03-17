using Godot;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public partial class MachineFighterBulletExplosion : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public float _attackDamage {get; set;} = Global.Instance.BulDmgMachineFighter;
	public override void _Ready()
	{
		//GD.Print("Explosion Instantiated!");
		AddToGroup("PlayerBullets");
		CpuParticles2D explosion = GetNode<CpuParticles2D>("CPUParticles2D");
		explosion.Emitting = true;
	}

	private void OnHitboxAreaEntered(Area2D area)
	{
		//GD.Print("Bul explosion method hit!");
		//only damage things that are enemy
		GD.Print(area.GetType());
		if (area.IsInGroup("Enemies"))
		{
			var enemy = area.GetNode<Enemy>(".");
			//GD.Print("Health Before Damage: " + enemy._health);
			enemy.TakeDamage(_attackDamage);
			
		}

	}

	private void OnExplosionFinished()
	{
		QueueFree();
	}
}
