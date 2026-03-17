using Godot;
using System;

public partial class Shockwave : Node2D
{
	public Timer ShockwaveTimer;
	public int ShockwaveCount = 0;
	
	private GpuParticles2D _shockwaveParticles;
	private ProgressBar _shockProgressBar;
	
	public override void _Ready()
	{
		ShockwaveTimer = GetNode<Timer>("ShockwaveTimer");
		ShockwaveTimer.Timeout += OnShockwaveTimerTimeout;
		
		_shockProgressBar = GetNode<ProgressBar>("ShockwaveProgressBar");
		_shockwaveParticles = GetNode<GpuParticles2D>("ShockwaveParticles");
	}
	//Process is just for debugging right now. It triggers shockwave every time spacebar is pressed
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("ui_accept"))
		{
			GD.Print("Space pressed");
			UseShockwave();
		}
		if (ShockwaveTimer != null && ShockwaveTimer.WaitTime > 0)
		{
			float fillAmount = (float)((ShockwaveTimer.WaitTime - ShockwaveTimer.TimeLeft) / ShockwaveTimer.WaitTime);
			_shockProgressBar.Value = fillAmount * 100.0f;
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
