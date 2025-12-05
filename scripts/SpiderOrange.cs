using Godot;
using System;

public partial class SpiderOrange : Area2D
{
	[Export] public PackedScene ExplosionScene;
	[Export] public float speed = 150f;
	[Signal] public delegate void SpiderDeathPointEventHandler();

	private Node2D player;

	public override void _Ready()
	{
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");
		AddToGroup("Spiders");

	}

	public override void _PhysicsProcess(double delta)
	{
		if (player == null) return;

		Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		GlobalPosition += direction * speed * (float)delta;
	}

private void _on_body_entered(Node body)
{
	
	if (body.Name == "TowerShip1")
	{
		if (body is TowerShip1 tower)
		{
			SpawnExplosion();
			tower.TakeDamage(tower.SpiderDamage);
		}
		Die();
	}
	
	if (body.IsInGroup("PlayerBullets"))
	{
		SpawnExplosion();
		body.QueueFree();
		Die();
		EmitSignal(SignalName.SpiderDeathPoint);
	}
}

private void SpawnExplosion()
{

	if (ExplosionScene == null)
	{
		GD.PrintErr("ERROR: ExplosionScene is not assigned in the inspector!");
		return;
	}

		Node2D explosion = ExplosionScene.Instantiate<Node2D>();
		
		explosion.GlobalPosition = GlobalPosition;
		
		GetTree().Root.AddChild(explosion);

}
	public void Die()
	{
		// Giving bots a random death sound
		// AudioStreamPlayer2D deathSound = GetNode<AudioStreamPlayer2D>("DeathSound1");


		// int randomNumber = GD.RandRange(1,2);

		// if (randomNumber == 1)
		// {
		// 	deathSound = GetNode<AudioStreamPlayer2D>("DeathSound1");
		// }
		// else
		// {
		// 	deathSound = GetNode<AudioStreamPlayer2D>("DeathSound2");
		// }
		
		// deathSound.Play();
		// The signal for Main script to see when a spider dies
		QueueFree();
	}

	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}
}
