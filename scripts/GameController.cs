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
		
		// Create weapon selection menu
		_weaponMenu = WeaponSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_weaponMenu);
		
		// Listen for when weapon is confirmed
		_weaponMenu.WeaponConfirmed += OnWeaponConfirmed;
		
		// Show menu
		_weaponMenu.Open();
	}
	
	//Listens for WeaponConfirmed from WeaponSelectionMenu
	//This receives weapon scene through the signal and equips it to the towership
	private void OnWeaponConfirmed(PackedScene weaponScene)
	{
		// Music stops after weapon has been selected
		var menuMusic  = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");

		if (menuMusic.Playing)
			menuMusic.Stop();

		if (!fightMusic.Playing)
			fightMusic.Play();
		// ------------------------

		_selectedWeaponScene = weaponScene;

		LoadLevel(1);

		GD.Print("Searching for TowerShip in main scene...");
		TowerShip1 towerShip = GetNode<TowerShip1>("/root/main/TowerShip1");

		if (towerShip != null)
		{
			towerShip.EquipWeapon(_selectedWeaponScene);
			GD.Print("Weapon equipped successfully");
		}
		else
		{
			GD.PrintErr("TowerShip not found!");
		}
	}


	private void LoadLevel(int levelIndex)
	{		
		int sceneArrayIndex = levelIndex - 1;
		
		//check to make sure levels are in bounds of the array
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
