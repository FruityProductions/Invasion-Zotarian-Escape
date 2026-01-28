using Godot;
using System;

public partial class GameController : Node
{
	[Export]
	public int CurrentLevelIndex { get; set; }

	[Export]
	public PackedScene[] LevelScenes { get; set; }

	[Export]
	public Node LevelRoot { get; set; }

	[Export]
	public CanvasLayer MenuUi { get; set; }

	private Node _currentLevelInstance;

	public override void _Ready()
	{
		// Don't load anything in _Ready - wait for StartGame() to be called from the menu
		CurrentLevelIndex = 0;
	}

	public void StartGame()
	{
		GD.Print("StartGame() called");

		// Can use this to debug which level starts first
		LoadLevel(1);
	}

	private void LoadLevel(int levelIndex)
	{
		GD.Print($"LoadLevel({levelIndex}) called");

		int sceneArrayIndex = levelIndex - 1;

		if (sceneArrayIndex < 0 || sceneArrayIndex >= LevelScenes.Length)
		{
			return;
		}

		foreach (Node child in LevelRoot.GetChildren())
		{
			child.QueueFree();
		}

		if (_currentLevelInstance != null && IsInstanceValid(_currentLevelInstance))
		{
			_currentLevelInstance.QueueFree();
			_currentLevelInstance = null;
		}

		Node newLevel = LevelScenes[sceneArrayIndex].Instantiate<Node>();
		LevelRoot.AddChild(newLevel);
		_currentLevelInstance = newLevel;
		CurrentLevelIndex = levelIndex;

		GD.Print($"Level {levelIndex} loaded successfully");
	}

	public void LoadNextLevel()
	{
		GD.Print("LoadNextLevel() called");

		int nextLevel = CurrentLevelIndex + 1;
		LoadLevel(nextLevel);
	}

	public void RestartLevel()
	{
		LoadLevel(CurrentLevelIndex);
	}

	public override void _Process(double delta)
	{
	}
}

