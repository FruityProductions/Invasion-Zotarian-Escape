using Godot;
using System;

public partial class BossBullet : Area2D
{
	public Double Speed = 500f; //pixels per second
	public Vector2 Direction = Vector2.Down;
	
	private AnimatedSprite2D _bulletAnimation;
	
	public override void _Ready()
	{
		GD.Print("Bullet ready, connecting signal");
		_bulletAnimation = GetNode<AnimatedSprite2D>("BulletAnimation");
		_bulletAnimation.AnimationFinished += OnAnimationFinished;
		_bulletAnimation.Play("fire");
		
		BodyEntered += OnBodyEntered;
	}
	public override void _Process(double delta)
	{
		//Position += Direction.Normalized() * (float)Speed * (float)delta;
	}
	private void OnAnimationFinished()
	{
		//After the bullet charge animation is finished, play the "charged" animation
		if(_bulletAnimation.Animation == "fire")
		{
			_bulletAnimation.Play("Charged"); 
		}
	}
	public void OnBodyEntered(Node body)
	{
		GD.Print("HIT SOMETHING: " + body.Name);
		if(body.IsInGroup("TowerShipGroup"))
		{
		body.Call("TakeDamage", 10);
		QueueFree();
		}
		if(body.IsInGroup("PlayerBullets"))
		{
			GD.Print(this);
			QueueFree();
		}
		//if body.isingroup towershiup...
	}
}
