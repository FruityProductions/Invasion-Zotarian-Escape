using Godot;
using System;

public partial class Settings : Control
{
	[Export] Button focusButton {get; set;}
	[Export] public Button controllerButton {get; set;}
	[Export] public Button keyboardMouseButton {get; set;}
	[Signal] public delegate void SettingsMenuQueueFreeEventHandler();

	private string _selected = "Controller";

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		focusButton.GrabFocus();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	// Logic for selected button and so that the buttons pop up when the other is selected
	public void OnControllerButtonPressed()
	{
		keyboardMouseButton.ButtonPressed = false;
		_selected = "Controller";
	}
	public void OnKeyboardButtonPressed()
	{
		controllerButton.ButtonPressed = false;
		_selected = "Keyboard";
	}

	// Whenever user selected back, that's when the changes are saved.
	public void OnConfirmButtonPressed()
	{
		if (_selected == "Controller")
		{
			Global.Instance.Controller = true;
		}
		else if (_selected == "Keyboard")
		{
			Global.Instance.Controller = false;
		}
		//remove menu
		QueueFree();

		// Emit Signal so we can pass focus to lower menu
		EmitSignal(SignalName.SettingsMenuQueueFree);

	}
}
