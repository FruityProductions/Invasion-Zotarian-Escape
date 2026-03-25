using Godot;
using System;

public partial class BossBullet : Node2D
{
	public Double Speed = 500f; //pixels per second
	public Vector2 Direction = Vector2.Down;
	
	private AnimatedSprite2D _bulletAnimation;
	
	public override void _Ready()
	{
		_bulletAnimation = GetNode<AnimatedSprite2D>("BulletAnimation");
		_bulletAnimation.AnimationFinished += OnAnimationFinished;
		_bulletAnimation.Play("fire");
		
		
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
}
