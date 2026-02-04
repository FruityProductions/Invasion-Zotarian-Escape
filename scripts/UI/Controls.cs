using Godot;
using System;

public partial class Controls : Control
{
	[Export] Button focusButton {get; set;}
	[Signal] public delegate void ControlMenuQueueFreeEventHandler();

    public override void _Ready()
    {
        focusButton.GrabFocus();
    }


	public void OnBackButtonPressed()
	{
		QueueFree();
		EmitSignal(SignalName.ControlMenuQueueFree);
	}
}
