using Godot;
using System;

public partial class GameController : Node
{
	[Export] public int CurrentLevelIndex { get; set; }
	[Export] public PackedScene[] LevelScenes { get; set; }
	[Export] public Node LevelRoot { get; set; }
	[Export] public CanvasLayer MenuUi { get; set; }
	[Export] public PackedScene WeaponSelectionMenuScene;
	
	private WeaponSelectionMenu _weaponMenu;
	private Node _currentLevelInstance;
	private PackedScene _selectedWeaponScene; // Store the weapon choice
	
	public override void _Ready()
	{
		CurrentLevelIndex = 0;
		
		if (MenuUi is BasicUi ui)
		{
			ui.StartGame += StartGame;
			ui.ReturnToMenu += ReturnToMenu;
		}
	}
	
	public void StartGame()
	{
		GD.Print("StartGame() called");
		
		if (MenuUi != null)
		{
			MenuUi.Visible = false;
		}
		
		// Create weapon selection menu
		_weaponMenu = WeaponSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_weaponMenu);
		
		// Listen for when weapon is confirmed
		_weaponMenu.WeaponConfirmed += OnWeaponConfirmed;
		
		// Show menu
		_weaponMenu.Open();
	}
	
	private void OnWeaponConfirmed(PackedScene weaponScene)
	{
		GD.Print("=== OnWeaponConfirmed called ===");
		GD.Print($"Weapon scene received: {weaponScene}");
		
		// Store the weapon choice
		_selectedWeaponScene = weaponScene;
		
		// NOW load the level (this creates the enemies, etc.)
		GD.Print("Loading level 1...");
		LoadLevel(1);
		
		// Find the TowerShip in the MAIN scene, not in the level
		GD.Print("Searching for TowerShip in main scene...");
		TowerShip1 towerShip = GetNode<TowerShip1>("/root/main/TowerShip1");
		
		
		if (towerShip != null)
		{
			GD.Print("TowerShip found! Equipping weapon...");
			towerShip.EquipWeapon(_selectedWeaponScene);
			GD.Print("Weapon equipped successfully");
		}
		else
		{
			GD.PrintErr("ERROR: TowerShip not found!");
		}
		
		GD.Print("=== OnWeaponConfirmed finished ===");
	}

	private void LoadLevel(int levelIndex)
	{
		GD.Print($"LoadLevel({levelIndex}) called");
		
		int sceneArrayIndex = levelIndex - 1;
		
		if (sceneArrayIndex < 0 || sceneArrayIndex >= LevelScenes.Length)
		{
			GD.PrintErr($"Level index {levelIndex} out of bounds!");
			return;
		}
		
		// Clear current level
		foreach (Node child in LevelRoot.GetChildren())
		{
			child.QueueFree();
		}
		
		// Load new level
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
	
	public void ReturnToMenu()
	{
		GD.Print("ReturnToMenu() called");
		
		foreach (Node child in LevelRoot.GetChildren())
			child.QueueFree();
		
		CurrentLevelIndex = 0;
		
		if (MenuUi != null)
			MenuUi.Visible = true;
		
		Global.Instance.XPCurrent = 0;
		Global.Instance.EmitSignal(nameof(Global.XPChanged), Global.Instance.XPCurrent, Global.Instance.XPMaxForLevelUp);
	}
}
