using Godot;
using System;

public partial class GameController : Node
{
	[Export] public int CurrentLevelIndex { get; set; }
	[Export] public PackedScene[] LevelScenes { get; set; }
	[Export] public Node LevelRoot { get; set; }
	[Export] public CanvasLayer MenuUi { get; set; }
	[Export] public PackedScene WeaponSelectionMenuScene;
	[Export] public PackedScene FighterSelectionMenuScene;
	
	private WeaponSelectionMenu _weaponMenu;
	private Node _currentLevelInstance;
	private PackedScene _selectedWeaponScene; // Store the weapon choice
	private WeaponSelectionMenu _fighterMenu;
	private PackedScene _selectedFighterWeaponScene;

	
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
		// Store the tower weapon choice
		_selectedWeaponScene = weaponScene;

		TowerShip1 towerShip = GetNode<TowerShip1>("/root/main/TowerShip1");

		if (towerShip != null)
		{
			towerShip.EquipWeapon(_selectedWeaponScene);
		}
		else
		{
			return;
		}

		_fighterMenu = FighterSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_fighterMenu);

		_fighterMenu.WeaponConfirmed += OnFighterWeaponConfirmed;
		_fighterMenu.Open();
	}

	private void OnFighterWeaponConfirmed(PackedScene weaponScene)
	{

		_selectedFighterWeaponScene = weaponScene;

		// Equip fighter weapon using fighter.equipWeapon
		Fighter fighter = GetNode<Fighter>("/root/main/Fighter");
		if (fighter != null)
		{
			fighter.EquipWeapon(_selectedFighterWeaponScene);
			GD.Print("Fighter weapon equipped successfully");
		}
		else
		{
			GD.PrintErr("Fighter not found!");
			return;
		}
		var menuMusic  = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");

		menuMusic.Stop();
		//load first level
		LoadLevel(3);

		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic"); 

		if (menuMusic.Playing) menuMusic.Stop();
		menuMusic.Stop();
		if (!fightMusic.Playing) fightMusic.Play();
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
		GD.Print("RestartLevel() called");
		ReloadCurrentLevelOnly();
	}

		
	public void ReturnToMenu()
	{
		GD.Print("ReturnToMenu() called");

		// Remove gameplay only
		foreach (Node child in LevelRoot.GetChildren())
			child.QueueFree();

		CurrentLevelIndex = 0;

		// Show title UI again
		if (MenuUi != null)
			MenuUi.Visible = true;

		// Reset XP properly and notify UI
		Global.Instance.XPCurrent = 0;
		Global.Instance.EmitSignal(
			nameof(Global.XPChanged),
			Global.Instance.XPCurrent,
			Global.Instance.XPMaxForLevelUp
		);

		// Stop gameplay music, resume menu music if needed
		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
		var menuMusic  = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");

		if (fightMusic.Playing) fightMusic.Stop();
		if (!menuMusic.Playing) menuMusic.Play();
	}
	private void ReloadCurrentLevelOnly()
	{
		// Clear current level
		foreach (Node child in LevelRoot.GetChildren())
			child.QueueFree();

		// Reload same level
		int sceneArrayIndex = CurrentLevelIndex - 1;
		if (sceneArrayIndex < 0 || sceneArrayIndex >= LevelScenes.Length)
			return;

		Node newLevel = LevelScenes[sceneArrayIndex].Instantiate<Node>();
		LevelRoot.AddChild(newLevel);
		_currentLevelInstance = newLevel;

		GD.Print($"Level {CurrentLevelIndex} reloaded");
	}

	//public void ReturnToMenu()
	//{
		//GD.Print("ReturnToMenu() called");
//
		//// Defer the reload so it doesn't happen during a physics callback (body_entered/area_entered/etc.)
		//GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
	//}


}
