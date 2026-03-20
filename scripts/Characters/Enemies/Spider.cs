using Godot;
using System;

public partial class Spider : Enemy
{
	public PackedScene ExplosionScene;
	public AudioStream ExplosionSound;
	//public Area2D SpiderOrange;
	[Export] public float speed = 150f;	
	[Signal] public delegate void SpiderDeathPointEventHandler();

	public override float _health {get; protected set;} = Global.Instance.SpiderHealth;
	private Node2D player;
	private bool _isDead = false;

	public PackedScene ScrapScene {get; set;} = GD.Load<PackedScene>("res://scenes/Items/Scrap.tscn");
	public override void _Ready()
	{
		//SpiderOrange = GetNode<Area2D>("spider_orange");
		//SpiderOrange.body_entered += OnBodyEntered;
		ExplosionSound = GD.Load<AudioStream>("res://assets/SoundEffects/spider_explosion.wav");
		ExplosionScene = GD.Load<PackedScene>("res://scenes/Effects/ScrapExplosion.tscn");
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");
		AddToGroup("Enemies");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		//if TowerShip is destroyed, return
		if (player == null) return;
		//point Vector2 direction towards Towership
		Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		//Add movement to spider
		GlobalPosition += direction * speed * (float)delta;
	}

	private void OnBodyEntered(Node body)
	{
		//If spider collides with TowerShip1 then spawn explosion and add damage to healthbar
		if (body.Name == "TowerShip1")
		{
			if (body is TowerShip1 tower)
			{
				tower.TakeDamage(tower.SpiderDamage);
			}

			Die();
		}
		if (body.IsInGroup("PlayerBullets"))
		{
			//TakeDamage(5f);  //Bullets deal damage, so no need to assign damage in the enemy script. Good for debugging if method works tho
			body.QueueFree(); // remove bullet
		}
	}
	
	private void SpawnExplosion()
	{
		if(ExplosionScene == null) return;
		//Instantiate the explosion scene
		Node2D explosion = ExplosionScene.Instantiate<Node2D>();
		//set explosion to current location
		explosion.GlobalPosition = GlobalPosition;
		//Add explosion to scene tree
		GetTree().Root.AddChild(explosion);
	}
	
	private void PlayExplosionSound()
	{
		//Create AudioStreamPlayer to play sound
		AudioStreamPlayer2D soundPlayer = new AudioStreamPlayer2D();
		//Stream is the AudioStream object to be played
		soundPlayer.Stream = ExplosionSound;
		// Add to root so it continues playing after spider is deleted
		GetTree().Root.AddChild(soundPlayer);
		
		// Play the sound
		soundPlayer.Play();
		
		// Delete the player after sound finishes
		soundPlayer.Finished += () => soundPlayer.QueueFree();
	}

	private void SpawnXP()
	{
		Scrap scrap = ScrapScene.Instantiate<Scrap>();
		GetTree().Root.AddChild(scrap);
		scrap.GlobalPosition = Position;
	}
	
	public override void Die()
	{
		// Spawn XP call deferred so that it doesn't interfer with physics rendering
		CallDeferred(nameof(SpawnXP));
		SpawnExplosion();
		PlayExplosionSound(); 
		QueueFree();
	}

}
