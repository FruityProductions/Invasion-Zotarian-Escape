using Godot;
using System;

public partial class AsteroidScrap : Area2D
{
	public int XpValue = 13;
	private AudioStreamPlayer2D _pickupSound;
	private Sprite2D _sprite;
	public override void _Ready()
	{
		  _pickupSound = GetNode<AudioStreamPlayer2D>("ScrapPickupSound");

		// //set an eventlistener for body entered
		// BodyEntered += OnBodyEntered;
		// Commented out because it is hooked up to the method on 
	}
	public void OnBodyEntered(Node body)
	{
		if (body is Fighter)
		{
			Global.Instance.AddXP(XpValue);

			if (_pickupSound != null)
			{
				// Detach sound from Scrap so it survives QueueFree
				RemoveChild(_pickupSound);
				GetTree().CurrentScene.AddChild(_pickupSound);
				_pickupSound.Play();
			}

			QueueFree(); 
		}
	}
}
