using Godot;
using System;

public partial class SpiderPurple : Area2D
{
	[Export] public PackedScene ExplosionScene;
	[Export] public AudioStream ExplosionSound;
	[Export] public float speed = 150f;

	[Export]
	public Health healthComponent {get; set;}
	
	[Signal] public delegate void SpiderDeathPointEventHandler();
	
	private Node2D player;

	public PackedScene ScrapScene {get; set;} = GD.Load<PackedScene>("res://scenes/Scrap.tscn");
	public override void _Ready()
	{
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");
		AddToGroup("Spiders");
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
		//if bullets collide with spider, then spawn explosion, clear from screen, call die method and emit signal SpiderDeathPoint for sound
		
		
		if (body.IsInGroup("PlayerBullets"))
		{
			body.QueueFree();
			Die(); //Removed to favor the new attack system
			//EmitSignal(SignalName.SpiderDeathPoint);
		}
		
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
		GetTree().Root.AddChild(explosion);
	}
	
	private void PlayExplosionSound()
	{
		//Create AudioStreamPlayer to play sound
		AudioStreamPlayer2D soundPlayer = new AudioStreamPlayer2D();
		//May also add AudioListener with AudioListener2d.make_current to play sound positionally 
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

	private void SpawnXP()
	{
		Scrap scrap = ScrapScene.Instantiate<Scrap>();
		GetTree().Root.AddChild(scrap);
		scrap.GlobalPosition = Position;
		//GD.Print("Spawn XP method hit");
	}
	
	public void Die()
	{
		// Spawn XP call deferred so that it doesn't interfer with physics rendering
		CallDeferred(nameof(SpawnXP));
		SpawnExplosion();
		PlayExplosionSound(); 
		QueueFree();
	}

		public void Damage(Attack attack)
	{
		if (healthComponent != null)
		{
			//if a health component is attached to this node, then damage that component.
			healthComponent.Damage(attack);
			if (healthComponent.health <= 0) Die();
		}
	}
	
}
