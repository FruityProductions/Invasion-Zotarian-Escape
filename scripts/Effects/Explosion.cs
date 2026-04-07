using Godot;
using System;

public partial class Explosion : Node2D
{
	public override void _Ready()
	{
		
		var sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		sprite.Play("Explode");
		
		// Connect the animation finished signal
		sprite.AnimationFinished += _on_animated_sprite_2d_animation_finished;
	}
	
	private void _on_animated_sprite_2d_animation_finished()
	{
		QueueFree();
	}
}
