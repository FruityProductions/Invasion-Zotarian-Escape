using Godot;
using System;

public partial class MiniBossDrednaught : Enemy
{
	//Signal so BossDrednaught knows when this mini boss dies
	[Signal] public delegate void DiedEventHandler();

	//Set by BossDrednaught when spawning
	public Node2D Towership;
	public PackedScene BulletScene;

	//Mini boss has less health than the main boss
	public override float _health { get; protected set; } = 250f;

	private Node2D _sprite;

	public override void _Ready()
	{
		//Get sprite node for rotation — assumes same scene structure as main boss
		_sprite = GetNode<Node2D>("Sprite2D");

		var hitArea = GetNode<Area2D>("Sprite2D/HitArea");
		hitArea.BodyEntered += OnBodyEntered;

		//Face the tower on spawn
		FacePlayer();
	}

	private void FacePlayer()
	{
		if (Towership == null || _sprite == null) return;
		Vector2 direction = (Towership.GlobalPosition - GlobalPosition).Normalized();
		_sprite.Rotation = direction.Angle() + Mathf.Pi / 2;
	}

	public void Shoot()
	{
		if (BulletScene == null || Towership == null) return;

		//Face the tower before shooting
		FacePlayer();

		var bullet = BulletScene.Instantiate<BossBullet>();
		bullet.GlobalPosition = GlobalPosition;

		Vector2 dir = (Towership.GlobalPosition - GlobalPosition).Normalized();
		bullet.Direction = dir;
		bullet.Rotation = dir.Angle();

		GetParent().AddChild(bullet);
	}

	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("PlayerBullets"))
		{
			if (body is Bullet bullet)
			{
				TakeDamage(bullet._attackDamage);
				body.QueueFree();
			}
		}
	}

	public override void Die()
	{
		GD.Print("Mini boss defeated");

		//Spawn explosion at this position
		var explosionScene = GD.Load<PackedScene>("res://scenes/Effects/BossExplosion.tscn");
		if (explosionScene != null)
		{
			var explosion = explosionScene.Instantiate<Node2D>();
			explosion.GlobalPosition = GlobalPosition;
			GetParent().AddChild(explosion);
		}

		//Notify BossDrednaught that this mini boss is dead
		EmitSignal(SignalName.Died);
		QueueFree();
	}
}
