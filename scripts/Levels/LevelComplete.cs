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
		var shockwave = GetNodeOrNull<Node>("/root/main/Shockwave");
		if (shockwave != null)
		{
			var shockwaveTimer = shockwave.GetNodeOrNull<Timer>("ShockwaveTimer");
			shockwaveTimer?.Stop();
		}
		_nextLevelButton.Pressed += OnNextLevelButtonPressed;
	}
	public void OnNextLevelButtonPressed()
	{
		_gameController.LoadNextLevel();
		QueueFree();
	}
}
