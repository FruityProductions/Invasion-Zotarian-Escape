using Godot;
using System;


public partial class Asteroid : Enemy
{
	public AudioStream ExplosionSound { get; set; }
	public PackedScene ExplosionParticles { get; set; }
	public PackedScene SmallerAsteroidScene { get; set; }
	public int Damage { get; set; } = 1;
	public float Speed { get; set; } = 100f;
	public override float _health {get; protected set;} = Global.Instance.AsteroidHealth;


//variable to make sure enemies die only once and play only one explosion
	private bool _isDead = false;
	//Node to find towership
	private Node2D player;
	//Set direction of asteroid
	private Vector2 _direction;

public override void _Ready()
{
	SmallerAsteroidScene = GD.Load<PackedScene>("res://scenes/Characters/Enemies/AsteroidSmall.tscn");
	ExplosionParticles = GD.Load<PackedScene>("res://scenes/Effects/ExplosionAsteroid.tscn");
	player = GetNode<Node2D>("/root/main/TowerShip1");
	ExplosionSound = GD.Load<AudioStream>("res://assets/SoundEffects/asteroid_explosion.wav");

	AddToGroup("Enemies");
	
	// Get direction toward tower
	Vector2 towardTower = (player.GlobalPosition - GlobalPosition).Normalized();
	
	//Trying to add variation so they don't move straight toward towership
	float randomOffset = (GD.Randf()) * Mathf.Pi / 9; //the higher the number, the less the variation
	//TowardTower is a vector pointing at tower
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
			//Enemy is superclass. Enemy.TakeDamage(int);
			TakeDamage(_health); //force health to 0 for Die() after hitting tower
		}
		if (body.IsInGroup("PlayerBullets"))
		{
			//Bullet script handles damage
			body.QueueFree(); // remove bullet
		}
	}

	private void SpawnExplosion()
	{
		if (ExplosionParticles == null) return;
		if(ExplosionParticles != null)
		{
			//Instantiate particle explosion
			var explosionParticles = ExplosionParticles.Instantiate<Node2D>();
			//Set globalPosition to asteriod
			explosionParticles.GlobalPosition = GlobalPosition;
			//Add explosion to scene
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
