using Godot;
using System;

public partial class GameController : Node
{
	[Export] public int CurrentLevelIndex { get; set; }
	[Export] public PackedScene[] LevelScenes { get; set; }
	[Export] public Node LevelRoot { get; set; }
	[Export] public CanvasLayer MenuUi { get; set; }

	private bool _tutorialComplete = false; //Tutorial was triggering LoadNextLevel more than once, so this helps guard against that 
	private PackedScene _weaponSelectionMenuScene; 
	private PackedScene _fighterSelectionMenuScene;//scene to store the fighter weapon menu. Reused for fighter and towership
	private WeaponSelectionMenu _weaponMenu; //WeaponSelectionMenu.tscn will be defined in StartGame using <PackedScene>_selectedWeaponScene
	private Node _currentLevelInstance; //Level Root node that contains non-constant scenes
	private WeaponSelectionMenu _fighterMenu; //WeaponSelectionMenu.tscn will be defined in StartGame using _weaponMenu. This is reused for fighter and towership

	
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
		MenuUi.Visible = false;
		LoadLevel(1); // Load tutorial level
	}
	public void TutorialFinished()
	{
		_weaponSelectionMenuScene = GD.Load<PackedScene>("res://scenes/UI/WeaponSelectionMenu.tscn");
		_fighterSelectionMenuScene = GD.Load<PackedScene>("res://scenes/UI/FighterSelectionMenu.tscn");

  
		// Create weapon selection menu
		_weaponMenu = _weaponSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_weaponMenu);
		
		// Listen for when weapon is confirmed
		_weaponMenu.WeaponConfirmed += OnWeaponConfirmed;
		
		// Show menu
		_weaponMenu.Open();
	}
	//Listens for WeaponConfirmed from WeaponSelectionMenu
	//This receives weapon scene through the signal and equips it to the towership
	//private void OnWeaponConfirmed(PackedScene weaponScene)
	private void OnWeaponConfirmed(PackedScene weaponScene)
	{
		TowerShip1 towerShip = GetNode<TowerShip1>("/root/main/TowerShip1");
		if (towerShip == null) return;

		towerShip.EquipWeapon(weaponScene);

		_fighterMenu = _fighterSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_fighterMenu);

		_fighterMenu.WeaponConfirmed += OnFighterWeaponConfirmed;
		_fighterMenu.Open();
	}

	private void OnFighterWeaponConfirmed(PackedScene weaponScene)
	{
		Fighter fighter = GetNode<Fighter>("/root/main/Fighter");
		if (fighter == null)
		{
			GD.PrintErr("Fighter not found!");
			return;
		}

		fighter.EquipWeapon(weaponScene);
		GD.Print("Fighter weapon equipped successfully");

		var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		menuMusic?.Stop();

		LoadLevel(2);

		var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
		if (fightMusic != null && !fightMusic.Playing) fightMusic.Play();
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
		if(CurrentLevelIndex == 1 && !_tutorialComplete)
		{
			_tutorialComplete = true;
			TutorialFinished();
			return;
		}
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
			
		GetTree().ReloadCurrentScene();

		Global.Instance.XPCurrent = 0;
		Global.Instance.EmitSignal(nameof(Global.XPChanged), Global.Instance.XPCurrent, Global.Instance.XPMaxForLevelUp);
	}


}
