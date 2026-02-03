using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
	[Export] public PackedScene settingsMenu {get; set;}
	[Export] public PackedScene controlsMenu {get; set;}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetTree().Paused = true;
	}

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("Pause"))
		{
			GetTree().Paused = false;
			this.QueueFree();
		}
    }

	public void OnResumeButtonPressed()
	{
		GetTree().Paused = false;
		QueueFree();
	}

	public void OnSettingsButtonPressed()
	{
		Settings settings = settingsMenu.Instantiate<Settings>();
		AddChild(settings);
	}

	public void OnControlsButtonPressed()
	{
		Controls control = controlsMenu.Instantiate<Controls>();
		AddChild(control);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
