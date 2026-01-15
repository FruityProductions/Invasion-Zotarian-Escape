using Godot;
using System;

public partial class ExplosionAsteroid : Area2D
{
	public override void _Ready()
	{
		// Grab the particles that are already part of this scene
		var particles = GetNode<GpuParticles2D>("ExplosionParticles");

		// Emit once
		particles.Emitting = true;

		// Auto-remove explosion when particles finish
		var timer = new Timer
		{
			WaitTime = particles.Lifetime + 0.1f,
			OneShot = true,
			Autostart = true
		};
		AddChild(timer);
		timer.Timeout += QueueFree;
	}
}
