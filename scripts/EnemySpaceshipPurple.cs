using Godot;
using System;

public partial class EnemySpaceshipPurple : Enemy
{
	[Export] public PackedScene ExplosionScene;
	[Export] public AudioStream ExplosionSound;
	[Signal] public delegate void EnemyDeathPointEventHandler();
	
	public float speed = Global.Instance.SpaceshipEnemySpeed;	
	
	/* Health was throwing an error when the global value was set here. It works fine in the Ready() method.
	This may need changed, but I have it like this for now because it runs fine like this. I cannot figure 
	out why speed is set here just fine, but health is not. */

	/* I am also not sure why variables work sometimes but others they don't. I'm happy to keep this approach */
	public override float _health {get; protected set;}//= Global.Instance.SpaceshipEnemyHealth
	private Node2D player;
	private bool _isDead = false;

	public PackedScene ScrapScene {get; set;} = GD.Load<PackedScene>("res://scenes/Scrap.tscn");


	public override void _Ready()
	{
		_health = Global.Instance.SpaceshipEnemyHealth;
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");
		AddToGroup("Spiders");
	}
	
	public override void _PhysicsProcess(double delta)
	{
		//if TowerShip is destroyed, return
		if (player == null) return;
		//point Vector2 direction towards Towership
		Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		Rotation = direction.Angle();
		//Add movement to spider
		GlobalPosition += direction * speed * (float)delta;
	}
	
	private void _on_body_entered(Node body)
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
		//if bullets collide with spider, then spawn explosion, clear from screen, call die method and emit signal SpiderDeathPoint for sound
		
		/*
		if (body.IsInGroup("PlayerBullets"))
		{
			body.QueueFree();
			// Running the inherited TakeDamage() method from Enemy Class. Using the global bullet damage for the autoCannon as the 
			TakeDamage(Global.Instance.BulDmgAuto);
			if (Health <= 0) Die();
			//Die(); //Removed to favor the new attack system
			//EmitSignal(SignalName.SpiderDeathPoint);
			
		}
		*/
				
		
	}
	
	private void SpawnExplosion()
	{
		if (ExplosionScene == null)
		{
			GD.PrintErr("ERROR: ExplosionScene is not assigned in the inspector!");
			return;
		}
		//Instantiate the explosion scene
		Node2D explosion = ExplosionScene.Instantiate<Node2D>();
		//set explosion to current location
		explosion.GlobalPosition = GlobalPosition;
		//Add explosion to scene tree
		GetTree().CurrentScene.AddChild(explosion);
	}
	
	private void PlayExplosionSound()
	{
		//Create AudioStreamPlayer to play sound
		AudioStreamPlayer2D soundPlayer = new AudioStreamPlayer2D();
		//Stream is the AudioStream object to be played
		soundPlayer.Stream = ExplosionSound;
		
		// Add to root so it continues playing after spider is deleted
		GetTree().CurrentScene.AddChild(soundPlayer);
		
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
		//GD.Print("Spawn XP method hit");
	}
	
	public override void Die()
	{
		// Spawn XP call deferred so that it doesn't interfer with physics rendering
		CallDeferred(nameof(SpawnXP));
		SpawnExplosion();
		PlayExplosionSound(); 
		QueueFree();
		//GD.Print("Health After Die() is called = " + _health);
	}

}
