using Godot;
using System;

public partial class BossBullet : Area2D
{
	public Double Speed = 500f; //pixels per second
	public Vector2 Direction = Vector2.Down;
	private AnimatedSprite2D _bulletAnimation;
	
public override void _Ready()
{
	GD.Print("PlayerBullet groups: ", GetGroups()); 
	if (IsInGroup("PlayerBullets"))
	{
		GD.Print("REMOVING WRONG GROUP FROM BOSS BULLET");
		RemoveFromGroup("PlayerBullets");
	}
	GD.Print("BossBullet groups: ", GetGroups());

	_bulletAnimation = GetNode<AnimatedSprite2D>("BulletAnimation");
	_bulletAnimation.AnimationFinished += OnAnimationFinished;
	_bulletAnimation.Play("fire");

	BodyEntered += OnBodyEntered;   
}
	public override void _Process(double delta)
	{
		Position += Direction.Normalized() * (float)Speed * (float)delta;
	}
	private void OnAnimationFinished()
	{
		//After the bullet charge animation is finished, play the "charged" animation
		if(_bulletAnimation.Animation == "fire")
		{
			_bulletAnimation.Play("Charged"); 
		}
	}
	private void OnBodyEntered(Node body)
	{
		GD.Print("HIT BODY: ", body.Name, " groups: ", body.GetGroups());
		
		// TowerShip hit
		if (body.IsInGroup("TowerShipGroup"))
		{
			body.Call("TakeDamage", 10);
			QueueFree();
			return;
		}
		// Player bullet hit
		if (body.IsInGroup("PlayerBullets"))
		{
			body.QueueFree();
			QueueFree();
		}
	}
}
