using Godot;
using System;

public partial class GameController : Node
{
	[Export]
	public int CurrentLevelIndex {get; private set; }
	
	//Scenes for Levels
	//Add elements(levels) to array and assign them to the scene in inspector: Level Scenes
	[Export]
	public PackedScene[] LevelScenes { get; set; } 
	
	//Node that will hold the currently loaded level scene
	[Export]
	public Node LevelRoot { get; set; }
	
	[Export]
	public CanvasLayer MenuUi { get; set; }
	
	//Reference to the active level instance
	//Currently Level** scenes are Type: Node; This must match level type
	private Node _currentLevelInstance;
		
		
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//Start in level 1. Main Scene's levelRoot is already there
		CurrentLevelIndex = 1;
	}
	
	// ****************************************** Level Controller Methods ********************************************************************************************************
	//Send in the index of the array corresponding to the level being loaded
private void LoadLevel(int levelIndex)
{
	/*
	Right now the level nodes are children of LevelRoot. 
	Nodes that need to stay persistent across levels are outside of the LevelRoot
	LevelRoot nodes are cleared and loaded for the next level
	We are always inside of main, so we call new levels GameController.LoadLevel so GameController does not have to be global*/
	// Level 1 is already in main, so reload the scene instead of instancing from the array.
	if (levelIndex == 1)
	{
		GetTree().ReloadCurrentScene();
		return;
	}

	// Level02 = index 0, so subtract 2
	int sceneArrayIndex = levelIndex - 2;

	// If out of range, restart to Level 1
	if (sceneArrayIndex < 0 || sceneArrayIndex >= LevelScenes.Length)
	{
		GetTree().ReloadCurrentScene();
		return;
	}

	// Clear LevelRoot children
	foreach (Node child in LevelRoot.GetChildren())
	{
		child.QueueFree();
	}

	// Free old instance
	if (_currentLevelInstance != null && IsInstanceValid(_currentLevelInstance))
	{
		_currentLevelInstance.QueueFree();
		_currentLevelInstance = null;
	}

	// Instantiate and attach new level
	Node newLevel = LevelScenes[sceneArrayIndex].Instantiate<Node>();
	LevelRoot.AddChild(newLevel);
	_currentLevelInstance = newLevel;

	CurrentLevelIndex = levelIndex;
}

	public void StartGame()
	{
		//Start at level 1
		//We do not need to access the levelScene array because level01 is already in main.
		//To start at different levels use LoadLevel(*) method
		CurrentLevelIndex = 1;
	}
	
	public void LoadNextLevel()
	{
		int nextLevel = CurrentLevelIndex + 1;
		LoadLevel(nextLevel);
	}
	
	public void RestartLevel()
	{
		LoadLevel(CurrentLevelIndex);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
