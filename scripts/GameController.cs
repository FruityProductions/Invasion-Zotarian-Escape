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
			// Hook up UI signals to listen for signals
		if (MenuUi is BasicUi ui)
		{
			ui.StartGame += StartGame;
			ui.ReturnToMenu += ReturnToMenu;
		}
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

		//Subtract 1 because the array starts at 0
		int sceneArrayIndex = levelIndex - 1;

		//Check to make sure scene index is within bounds
		if (sceneArrayIndex < 0 || sceneArrayIndex >= LevelScenes.Length)
		{
			return;
		}

		//clear the current level children so the next level can be added
		foreach (Node child in LevelRoot.GetChildren())
		{
			child.QueueFree();
		}

		//create node for newlevel root to fill the level
		Node newLevel = LevelScenes[sceneArrayIndex].Instantiate<Node>();
		//add 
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

	//public override void _Process(double delta)
	//{
	//}
	public void ReturnToMenu()
	{
		GD.Print("ReturnToMenu() called");

		// Clear everything from current level root
		foreach (Node child in LevelRoot.GetChildren())
			child.QueueFree();

		//set level to 0
		CurrentLevelIndex = 0;

		// Show Basic UI again 
		if (MenuUi != null)
			MenuUi.Visible = true;

		//Reset xp and call signal to update xp bar
		Global.Instance.XPCurrent = 0;
		Global.Instance.EmitSignal(nameof(Global.XPChanged), Global.Instance.XPCurrent, Global.Instance.XPMaxForLevelUp);
	}

}
