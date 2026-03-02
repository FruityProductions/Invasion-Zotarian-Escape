using Godot;
using System;

public partial class GameController : Node
{
	[Export] public PackedScene[] LevelScenes { get; set; }
	
	private int _currentLevelIndex;
	private Node _levelRoot;
	private CanvasLayer _menuUi;
	private PackedScene _weaponSelectionMenuScene; 
	private PackedScene _fighterSelectionMenuScene;//scene to store the fighter weapon menu. 
	private WeaponSelectionMenu _weaponMenu; //WeaponSelectionMenu.tscn will be loaded in StartGame using <PackedScene>_selectedWeaponScene
	private Node _currentLevelInstance; //Level Root node that contains non-constant scenes
	private WeaponSelectionMenu _fighterMenu; //WeaponSelectionMenu.tscn will be loaded in StartGame using _weaponMenu. 

	
	public override void _Ready()
	{
		_currentLevelIndex = 0;
		_levelRoot = GetParent().GetNode<Node>("LevelRoot");
		_menuUi = GetParent().GetNode<CanvasLayer>("BasicUI");
		if (_menuUi is BasicUi ui)
		{
			ui.StartGame += StartGame;
			ui.ReturnToMenu += ReturnToMenu;
		}
	}
	
	public void StartGame()
	{
		GD.Print("StartGame() called");
		//Load scene during start game
		_weaponSelectionMenuScene = GD.Load<PackedScene>("res://scenes/UI/WeaponSelectionMenu.tscn");
		_fighterSelectionMenuScene = GD.Load<PackedScene>("res://scenes/UI/FighterSelectionMenu.tscn");

  
		// Fill <WeaponSelectionMenu>_weaponMenu with packed scene _WeaponSelectionMenu
		_weaponMenu = _weaponSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_weaponMenu);
		
		// Create listener for confirm button to be clicked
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

//USE THIS LINE FOR DEBUGGING
		LoadLevel(1);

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
		foreach (Node child in _levelRoot.GetChildren())
		{
			child.QueueFree();
		}
		
		// Load new level
		Node newLevel = LevelScenes[sceneArrayIndex].Instantiate<Node>();
		_levelRoot.AddChild(newLevel);
		_currentLevelInstance = newLevel;
		_currentLevelIndex = levelIndex;
		
		GD.Print($"Level {levelIndex} loaded successfully");
	}
	
	public void LoadNextLevel()
	{
		GD.Print("LoadNextLevel() called");
		int nextLevel = _currentLevelIndex + 1;
		LoadLevel(nextLevel);
	}
	
	public void RestartLevel()
	{
		LoadLevel(_currentLevelIndex);
	}
	
	public void ReturnToMenu()
	{
		GD.Print("ReturnToMenu() called");
		//Using QueueFree clear each child in LevelRoot
		foreach (Node child in _levelRoot.GetChildren())
			child.QueueFree();
		
		_currentLevelIndex = 0;
		
		if (_menuUi != null)
		//Set menu to visible
			_menuUi.Visible = true;
		//ReloadCurrensScene to reload main
		GetTree().ReloadCurrentScene();

		Global.Instance.XPCurrent = 0;
		Global.Instance.EmitSignal(nameof(Global.XPChanged), Global.Instance.XPCurrent, Global.Instance.XPMaxForLevelUp);
	}


}
