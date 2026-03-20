using Godot;
using System;

public partial class LevelComplete : CanvasLayer
{
	private GameController _gameController;
	private Button _nextLevelButton;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_nextLevelButton = GetNode<Button>("NextLevelButton");
		_gameController = GetNode<GameController>("/root/main/GameController");
		_nextLevelButton.Pressed += OnNextLevelButtonPressed;
	}
	public void OnNextLevelButtonPressed()
	{
		_gameController.LoadNextLevel();
		QueueFree();
	}
}
