using Godot;
using System;

public partial class AutoCannonBullet : Bullet
{
	[Export]
	PackedScene BulletExplosionScene;
	public override void _Ready()
	{
		AddToGroup("ProjectilesParentGroup");

	}

	public new void OnBodyEntered(Node2D body)
	{
		AcBulletExplosion explosion = BulletExplosionScene.Instantiate<AcBulletExplosion>();
		explosion.Position = Position;
		CpuParticles2D particles = GetNode<CpuParticles2D>("CPUParticles2D");
		particles.Emitting = true;
		QueueFree();
	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}
}
