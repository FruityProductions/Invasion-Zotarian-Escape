using Godot;
using System;

public partial class Shockwave : Node2D
{
	[Signal]
	public delegate void ShockwaveCooldownChangedEventHandler(float value, float max, int count);//signal sent to 

	public Timer ShockwaveTimer;
	public int ShockwaveCount = 0;
	//get particles to display on screen
	private GpuParticles2D _shockwaveParticles;
	private AudioStreamPlayer2D _shockwaveSounds;
	private AudioStreamPlayer2D _shockwaveFired
	;
	
	public override void _Ready()
	{
		foreach (Node child in GetChildren())
		{
			GD.Print("Child: " + child.Name);
		}
		//get timer and set a method to be called every timeout
		ShockwaveTimer = GetNode<Timer>("ShockwaveTimer");
		ShockwaveTimer.Timeout += OnShockwaveTimerTimeout;
		// Shockwave timer starts when it is created
		ShockwaveTimer.Start();
		_shockwaveSounds = GetNode<AudioStreamPlayer2D>("ShockwaveAddedSound");
		_shockwaveFired = GetNode<AudioStreamPlayer2D>("ShockwaveFiredSound");
		//Get shockwaveparticles to display particle effect
		_shockwaveParticles = GetNode<GpuParticles2D>("ShockwaveParticles");
	}

	public override void _Process(double delta)
	{
		// "Q" is shockwave. Whenever "Q" is pressed a shockwave will trigger if available
		if (Input.IsActionJustPressed("Shockwave"))
		{
			UseShockwave();
		}

		// Emit cooldown progress every frame. This will visually display when progress bar fills up
		if (ShockwaveTimer != null)
		{
			//must find current value and max to display progress in progress bar
			float value = (float)(ShockwaveTimer.WaitTime - ShockwaveTimer.TimeLeft);
			float max = (float)ShockwaveTimer.WaitTime;
		//Signal is emitted every frame. This is heard in BasicUI which then calls OnshockwaveCooldownChanged with values: value and max
			EmitSignal(SignalName.ShockwaveCooldownChanged, value, max, ShockwaveCount);
		}
	}

	public void OnShockwaveTimerTimeout()
	{
		ShockwaveCount += 1;

		_shockwaveSounds.Play(); // play sound

		GD.Print($"Shockwave Count: {ShockwaveCount}");

		ShockwaveTimer.Start(); // restart timer so it keeps filling again
	}
		
	public void UseShockwave()
	{
		if (ShockwaveCount > 0)
		{
			ShockwaveCount--;
			TriggerShockwave();
		}
	}

	private void TriggerShockwave()
	{
		_shockwaveFired.Play();
		//restart particle effect so it shows on screen
		_shockwaveParticles.Restart();

//Damage is currently 250. This will destroy everything on screen
		float damage = 250f; // adjust as needed

//Everything in group Enemies is affected by this
		var enemies = GetTree().GetNodesInGroup("Enemies");

		foreach (Node node in enemies)
		{
			if (node is Enemy enemy)
			{
				//call TakeDamage() from Enemy superclass
				enemy.TakeDamage(damage);
			}
		}
	}
}
