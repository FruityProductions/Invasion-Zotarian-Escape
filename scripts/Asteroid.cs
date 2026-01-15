using Godot;
using System;


public partial class Asteroid : Enemy
{
	[Export] public float Speed = 150f;
	[Export] public PackedScene ExplosionScene;
	[Export] public AudioStream ExplosionSound;
	[Export] public PackedScene ExplosionParticles;
	


	private Node2D player;
	private Vector2 _direction;

public override void _Ready()
{
	AddToGroup("Enemies");
	player = GetNode<Node2D>("/root/main/TowerShip1");
	
	// Get direction toward tower
	Vector2 towardTower = (player.GlobalPosition - GlobalPosition).Normalized();
	
	// Add some random variation (±45 degrees)
	float randomOffset = (GD.Randf() - 0.5f) * Mathf.Pi / 2; // -45° to +45°
	_direction = towardTower.Rotated(randomOffset);
}


	public override void _Process(double delta)
	{
		if (player == null) return;

		Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		GlobalPosition += direction * Speed * (float)delta;
	}

	private void OnBodyEntered(Node body)
	{
		if (body.IsInGroup("PlayerBullets"))
		{
			Die();
			SpawnExplosion();
			body.QueueFree();
			QueueFree();
		}
	else if (body is TowerShip1 tower)
	{
		// Damage the tower by 10
		tower.TakeDamage(5); 
		
		// Destroy the asteroid
		SpawnExplosion();
		QueueFree();
		}
	}

	private void SpawnExplosion()
	{
		if (ExplosionScene == null) return;

		Node2D explosion = ExplosionScene.Instantiate<Node2D>();
		explosion.GlobalPosition = GlobalPosition;
		GetTree().Root.AddChild(explosion);
		var explosionParticles = ExplosionParticles.Instantiate<Node2D>();
		explosionParticles.GlobalPosition = GlobalPosition;
		GetTree().CurrentScene.AddChild(explosionParticles);

	}
	
	private void PlayExplosionSound()
	{
		//Create AudioStreamPlayer to play sound
		AudioStreamPlayer2D soundPlayer = new AudioStreamPlayer2D();
		//ExplosionSound is in the inspector
		//Stream is the AudioStream object to be played
		soundPlayer.Stream = ExplosionSound;
		
		// Add to root so it continues playing after spider is deleted
		GetTree().Root.AddChild(soundPlayer);
		
		// Play the sound
		soundPlayer.Play();
		
		// Delete the player after sound finishes
		soundPlayer.Finished += () => soundPlayer.QueueFree();
	}

		public void Die()
	{
		PlayExplosionSound(); 
		QueueFree();
	}
}
