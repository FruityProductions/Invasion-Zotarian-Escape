using Godot;

public partial class Asteroid : Area2D
{
	[Export] public float Speed = 150f;
	[Export] public PackedScene ExplosionScene;
	[Export] public AudioStream ExplosionSound;


	private Node2D player;

	public override void _Ready()
	{
		AddToGroup("Enemy");
		player = GetTree().CurrentScene.GetNode<Node2D>("TowerShip1");
	}

	public override void _Process(double delta)
	{
		//if (player == null) return;
//
		//Vector2 direction = (player.GlobalPosition - GlobalPosition).Normalized();
		//GlobalPosition += direction * Speed * (float)delta;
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
	}

	private void SpawnExplosion()
	{
		if (ExplosionScene == null) return;

		Node2D explosion = ExplosionScene.Instantiate<Node2D>();
		explosion.GlobalPosition = GlobalPosition;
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

		public void Die()
	{
		PlayExplosionSound(); 
		QueueFree();
	}
}
