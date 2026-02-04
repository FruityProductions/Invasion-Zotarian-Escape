using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
	[Export] Button focusButton {get; set;}
	[Export] public PackedScene settingsMenu {get; set;}
	[Export] public PackedScene controlsMenu {get; set;}
	[Signal] public delegate void PauseMenuQueueFreeEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

		GetTree().Paused = true;
		focusButton.GrabFocus();
		
		// Instantiated here so we can hook up signals


	}

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("Pause"))
		{
			GetTree().Paused = false;
			QueueFree();
			EmitSignal(SignalName.PauseMenuQueueFree);
		}
    }

	public void OnResumeButtonPressed()
	{
		GetTree().Paused = false;
		QueueFree();
		EmitSignal(SignalName.PauseMenuQueueFree);
	}

	public void OnSettingsButtonPressed()
	{		
		Settings settings = settingsMenu.Instantiate<Settings>();
		settings.SettingsMenuQueueFree += OnSettingsMenuQueueFree;
		AddChild(settings);
	}

	public void OnControlsButtonPressed()
	{
		Controls control = controlsMenu.Instantiate<Controls>();
		control.ControlMenuQueueFree += OnControlMenuQueueFree;
		AddChild(control);
	}

	public void OnControlMenuQueueFree()
	{
		focusButton.GrabFocus();
	}

	public void OnSettingsMenuQueueFree()
	{
		focusButton.GrabFocus();
	}
}
