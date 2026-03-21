using Godot;
using System;

public partial class BossDrednaught : Area2D
{
	public PackedScene BulletScene;
	public int MaxHealth = 1000;
	private int _currentHealth;
	private Timer _attackTimer;

	public override void _Ready()
	{
		BulletScene = GD.Load<PackedScene>("res://scenes/Weapons/Bullets/AutoCannonBullet.tscn");
		_currentHealth = MaxHealth;

		_attackTimer = GetNode<Timer>("AttackTimer");
		_attackTimer.Timeout += OnAttackTimerTimeout;
		_attackTimer.Start();
	}

	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("player_bullet"))
		{
			TakeDamage(10);
			body.QueueFree(); // destroy bullet
		}
	}
//I just want to see the object on screen and spawning bullets. Need to redo process.
	public override void _Process(double delta)
	{
		Position += new Vector2(0, 50 * (float)delta); 
	}
	private void OnAttackTimerTimeout()
	{
		Shoot();
	}
	
	private void TakeDamage(int amount)
	{
		_currentHealth -= amount;

		if (_currentHealth < MaxHealth / 2)
		{
			EnterPhase2();
		}

		if (_currentHealth <= 0)
		{
			Die();
		}
	}

	private void EnterPhase2()
	{
		GD.Print("Phase 2!");

		_attackTimer.WaitTime = 0.5f; // faster attacks
	}
	private void Shoot()
	{
		var bullet = BulletScene.Instantiate<Node2D>();
		GetParent().AddChild(bullet);

		bullet.GlobalPosition = GlobalPosition;
	}
	private void Die()
	{
		GD.Print("Boss defeated");

		QueueFree();
	}

}
