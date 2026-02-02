using Godot;
using System;


public partial class Asteroid : Enemy
{//
	[Export] public float Speed = 100f;
	[Export] public AudioStream ExplosionSound;
	[Export] public PackedScene ExplosionParticles;
	[Export] public PackedScene SmallerAsteroidScene { get; set; }
	[Export] public int Damage { get; set; } = 1;

	public override float _health {get; protected set;} = Global.Instance.AsteroidHealth;


//variable to make sure enemies die only once and play only one explosion
	private bool _isDead = false;
	private Node2D player;
	private Vector2 _direction;

public override void _Ready()
{
	AddToGroup("Enemies");
	player = GetNode<Node2D>("/root/main/TowerShip1");
	
	// Get direction toward tower
	Vector2 towardTower = (player.GlobalPosition - GlobalPosition).Normalized();
	
	//Trying to add variation so they don't move straight toward towership
	float randomOffset = (GD.Randf()) * Mathf.Pi / 9; //the higher the number, the less the variation
	_direction = towardTower.Rotated(randomOffset);
}


	public override void _Process(double delta)
	{
		if (player == null) return;
		
		//Move the asteroid each frame
		GlobalPosition += _direction * Speed * (float)delta;
	}

	private void OnBodyEntered(Node body)
	{
		if(body is TowerShip1 tower)
		{
			tower.TakeDamage(5);
			//Tower impact always destroys asteroid
			TakeDamage(_health); //force health to 0 for Die()
		}
		if (body.IsInGroup("PlayerBullets"))
		{
			//TakeDamage(1f);   // Not needed. Bullets deal damage to enemies and will call the TakeDamage method
			body.QueueFree(); // remove bullet
		}
	}

	private void SpawnExplosion()
	{
		if (ExplosionParticles == null) return;
		if(ExplosionParticles != null)
		{
			GD.Print("ExplosionParticles hit");
			var explosionParticles = ExplosionParticles.Instantiate<Node2D>();
			explosionParticles.GlobalPosition = GlobalPosition;
			GetTree().CurrentScene.AddChild(explosionParticles);
		}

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

		public override void Die()
	{
		SpawnExplosion();
		PlayExplosionSound();
		
		//spawn small asteroids 
		if(SmallerAsteroidScene != null)
		{
			for(int i = 0; i < 2; i++)
			{
				//Instantiate the smaller asteroid
				var smallAsteroid = SmallerAsteroidScene.Instantiate<AsteroidSmall>();

				// Place at same location
				smallAsteroid.GlobalPosition = GlobalPosition;

				// Choose random direction
				Vector2 direction = new Vector2(
					(float)GD.RandRange(-1.0, 1.0),
					(float)GD.RandRange(-1.0, 1.0)
				).Normalized();
				//assign direction to small asteroid
				smallAsteroid.MoveDirection = direction;
				
				//Add to scene
				GetTree().CurrentScene.AddChild(smallAsteroid);
			}
		}
		QueueFree();
	}
}
