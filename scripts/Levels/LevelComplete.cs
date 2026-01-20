using Godot;
using System;

public partial class LevelComplete : CanvasLayer
{
	private GameController _gameController;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_gameController = GetNode<GameController>("/root/main/GameController");

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void OnNextLevelButtonPressed()
	{
		GD.Print("OnNextLevelButtonPressed");
		_gameController.LoadNextLevel();
		QueueFree();
	}
}
