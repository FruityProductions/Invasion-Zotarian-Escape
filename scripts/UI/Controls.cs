using Godot;
using System;

public partial class Controls : Control
{

	public void OnBackButtonPressed()
	{
		QueueFree();
	}
}
