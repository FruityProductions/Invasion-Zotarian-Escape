
using Godot;
using System;

public partial class GameController : Node
{
	//Array holds levels. Order of levels is assigned in inspector
	[Export] public PackedScene[] LevelScenes { get; set; }
	[Export] private int _levelDebug = 0;
	[Export] private bool startWithTowerTurret;

	//Keep track of the index of the array
	private int _currentLevelIndex;
	//Everything that is not constant throughout the game is reset in levelRoot
	private Node _levelRoot;
	//BasicUI scene to open ui.
	private BasicUi _ui;

	//Scene to hold tower and fighter weapon selection menu
	private PackedScene _towerMenuScene;
	private PackedScene _fighterMenuScene;

	//Instance of weapon and fighter selection menu
	private WeaponSelectionMenu _towerMenuInstance;
	private FighterSelectionMenu _fighterMenuInstance;

	public override void _Ready()
	{
		//Set current level index to 0 for opening
		_currentLevelIndex = 0;

		//Get nodes from main scene: LevelRoot and BasicUI
		_levelRoot = GetNode<Node>("../LevelRoot");
		_ui = GetNode<BasicUi>("../BasicUI");
	
		//Check to see if UI is null
		if (_ui != null)
		{
			//Connect signals StartGame and ReturnToMenu from BasicUI. 
			_ui.StartGame += StartGame;
			_ui.ReturnToMenu += ReturnToMenu;
			_ui.StartTutorial += StartTutorial;
		}

		// Load menu scenes, but do not do anything with them yet
		_towerMenuScene = GD.Load<PackedScene>("res://scenes/UI/WeaponSelectionMenu.tscn");
		_fighterMenuScene = GD.Load<PackedScene>("res://scenes/UI/FighterSelectionMenu.tscn");
	}

	public void StartGame()
	{
		GD.Print("StartGame() called");
		//Hide opening menu ui.
		if (_ui != null)
		{
			_ui.Visible = false;
		} 

		//First we open tower weapon selection menu
		//OpenTowerWeaponMenu();

		// Now asks player to select a fighter type, then a colony ship weapon is given upon first XP level up
		OpenFighterWeaponMenu();
	}

	private void OpenTowerWeaponMenu()
	{
		// cleanup in case something already exists
		_towerMenuInstance?.QueueFree();
		//set TowerMenuInstance to the scene loaded above
		_towerMenuInstance = _towerMenuScene.Instantiate<WeaponSelectionMenu>();
		//Add child to current scene.
		GetTree().CurrentScene.AddChild(_towerMenuInstance);

		// Subscribe to this signal so when confirm is clicked towerMenuInstance
		_towerMenuInstance.WeaponConfirmed += OnTowerWeaponConfirmed;
		//_towerMenuInstance.Open();
	}

	private void OnTowerWeaponConfirmed(PackedScene weaponScene)
	{
		GD.Print("Tower Weapon confirmation hit");
		var tower = GetTree().CurrentScene.GetNodeOrNull<TowerShip1>("TowerShip1");
		if (tower == null)
		{
			GD.PrintErr("TowerShip1 not found in CurrentScene.");
			return;
		}

		tower.EquipWeapon(weaponScene);

		// Close tower menu after selection
		_towerMenuInstance?.QueueFree();
		_towerMenuInstance = null;

		
		OpenFighterWeaponMenu();
	}

	private void OpenFighterWeaponMenu()
	{
		_fighterMenuInstance?.QueueFree();


		_fighterMenuInstance = _fighterMenuScene.Instantiate<FighterSelectionMenu>();
		GetTree().CurrentScene.AddChild(_fighterMenuInstance);

		_fighterMenuInstance.WeaponConfirmed += OnFighterWeaponConfirmed;
		_fighterMenuInstance.Open();

	}

	private void OnFighterWeaponConfirmed(PackedScene weaponScene)
	{
		var fighter = GetTree().CurrentScene.GetNodeOrNull<Fighter>("Fighter");
		if (fighter == null)
		{
			GD.PrintErr("Fighter not found in CurrentScene.");
			return;
		}
		fighter.EquipWeapon(weaponScene);

		_fighterMenuInstance?.QueueFree();
		_fighterMenuInstance = null;

		// Music swap
		GetTree().CurrentScene.GetNodeOrNull<AudioStreamPlayer>("MenuMusic")?.Stop();
		var fightMusic = GetTree().CurrentScene.GetNodeOrNull<AudioStreamPlayer2D>("FightMusic");
		if (fightMusic != null && !fightMusic.Playing) fightMusic.Play();
		_ui.Visible = true;     // re-show BasicUI if you hid it
		_ui.ShowHUD();
		
		var shockwave = GetTree().CurrentScene.GetNodeOrNull<Shockwave>("Shockwave");
		if (shockwave?.ShockwaveTimer != null)
		{
			shockwave.ShockwaveTimer.Start();
		}
		LoadLevel(3); //********************************************************************** CHANGE STARTING LEVEL HERE ************************************************************/
		
		if (startWithTowerTurret == true)
		{
			Global.Instance.AddXP(100);
		}
	}

	private void LoadLevel(int levelIndex)
	{
		int idx = levelIndex - 1;
		if (idx < 0 || idx >= LevelScenes.Length)
		{
			GD.PrintErr($"Invalid level index {levelIndex}");
			return;
		}

		// Clear current level content (ONLY place level nodes are deleted)
		foreach (Node child in _levelRoot.GetChildren())
			child.QueueFree();

		Node level = LevelScenes[idx].Instantiate();
		_levelRoot.AddChild(level);

		_currentLevelIndex = levelIndex;
		GD.Print($"Loaded level {levelIndex}");
	}

	public void LoadNextLevel()
	{
		LoadLevel(_currentLevelIndex + 1);
	}


	public void ReturnToMenu()
	{
		GD.Print("ReturnToMenu()");
		Global.Instance.XPCurrent = 0;
		Global.Instance.ResetUpgrades(); // Doesn't do anything right now, but will be set up before State
		GetTree().ReloadCurrentScene();
	}
	public void StartTutorial()
	{
		_ui.GetNode<MarginContainer>("StartMenu").Hide();
		_ui.titleCard?.Hide();
		LoadLevel(1);
	}
}
