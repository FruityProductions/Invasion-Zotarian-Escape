using Godot;
using System;

public partial class AsteroidSmall : Enemy
{
	[Export] public float Speed = 75f;
	[Export] public PackedScene ExplosionScene;
	[Export] public AudioStream ExplosionSound;
	[Export] public PackedScene ExplosionParticles;
	[Export] public int Damage = 10;
	public override float _health {get; protected set;} = Global.Instance.SmallAsteroidHealth;
	
	//This is set by the big asteroid when it spawns these children
	public Vector2 MoveDirection { get; set; } = Vector2.Zero;

	
	public override void _Ready()
	{
		AddToGroup("Enemies");
		
		if(_health <= 0f) _health = 1f;
	}
	public override void _Process(Double delta)
	{
		GlobalPosition += MoveDirection * Speed * (float)delta;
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
			//TakeDamage(1f);   // TakeDamage() method is called in bullet script
			body.QueueFree(); // remove bullet
		}
	}
	public override void Die()
	{
		SpawnExplosion();
		PlayExplosionSound();
		QueueFree();
	}
	public void SpawnExplosion()
	{
		if(ExplosionScene != null)
		{
			var explosion = ExplosionScene.Instantiate<Node2D>();
			explosion.Scale = new Vector2(.25f, .25f);
			explosion.GlobalPosition = GlobalPosition;
			GetTree().Root.AddChild(explosion);

		}
		if(ExplosionParticles != null)
		{
			var explosionParticles = ExplosionParticles.Instantiate<Node2D>();
			explosionParticles.GlobalPosition = GlobalPosition;
			GetTree().CurrentScene.AddChild(explosionParticles);
		}
	}
	private void PlayExplosionSound()
	{
		if(ExplosionSound == null) return;
		var soundPlayer	= new AudioStreamPlayer2D
		{
			Stream = ExplosionSound
		};
		GetTree().Root.AddChild(soundPlayer);
		soundPlayer.Play();
		soundPlayer.Finished += () => soundPlayer.QueueFree();
	}
}
