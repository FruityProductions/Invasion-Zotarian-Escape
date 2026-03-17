using Godot;
using System;

public partial class Shockwave : Node2D
{
	private GpuParticles2D _shockwaveParticles;
	public Timer ShockwaveTimer;
	public int ShockwaveCount = 0;
	
	public override void _Ready()
	{
		_shockwaveParticles = GetNode<GpuParticles2D>("ShockwaveParticles");

		ShockwaveTimer = GetNode<Timer>("ShockwaveTimer");
		ShockwaveTimer.Timeout += OnShockwaveTimerTimeout;
	}
	//Process is just for debugging right now. It triggers shockwave every time spacebar is pressed
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_accept"))
		{
			GD.Print("Space pressed");
			UseShockwave();
		}
	}
	public void OnShockwaveTimerTimeout()
	{
		ShockwaveCount += 1;
		GD.Print($"Shockwave Count added. Shockwave count: {ShockwaveCount}");
	}
		
	public void UseShockwave()
	{
		if(ShockwaveCount > 0)
		{
			ShockwaveCount--;
			GD.Print($"Shockwave USED. Remaining: {ShockwaveCount}");
			
			TriggerShockwave();
		}
		else
		{
			GD.Print("No shockwaves available");
		}
	}
	private void TriggerShockwave()
	{
		_shockwaveParticles.Restart();
		GD.Print("Shockwave particles triggered!");
	}
}
