//using Godot;
//using System;
//
//public partial class GameController : Node
//{
	//[Export] public PackedScene[] LevelScenes { get; set; }
	//
	//private int _currentLevelIndex;
	//private Node _levelRoot;
	//private CanvasLayer _menuUi;
	//private PackedScene _weaponSelectionMenuScene; 
	//private PackedScene _fighterSelectionMenuScene;//scene to store the fighter weapon menu. 
	//private WeaponSelectionMenu _weaponMenu; //WeaponSelectionMenu.tscn will be loaded in StartGame using <PackedScene>_selectedWeaponScene
	//private Node _currentLevelInstance; //Level Root node that contains non-constant scenes
	//private WeaponSelectionMenu _fighterMenu; //WeaponSelectionMenu.tscn will be loaded in StartGame using _weaponMenu. 
//
	//
	//public override void _Ready()
	//{
		//_currentLevelIndex = 0;
		//_levelRoot = GetParent().GetNode<Node>("LevelRoot");
		//_menuUi = GetParent().GetNode<CanvasLayer>("BasicUI");
		//if (_menuUi is BasicUi ui)
		//{
			//ui.StartGame += StartGame;
			//ui.ReturnToMenu += ReturnToMenu;
		//}
	//}
	//
	//public void StartGame()
	//{
		//GD.Print("StartGame() called");
		////Load scene during start game
		//_weaponSelectionMenuScene = GD.Load<PackedScene>("res://scenes/UI/WeaponSelectionMenu.tscn");
		//_fighterSelectionMenuScene = GD.Load<PackedScene>("res://scenes/UI/FighterSelectionMenu.tscn");
//
  //
		//// Fill <WeaponSelectionMenu>_weaponMenu with packed scene _WeaponSelectionMenu
		//_weaponMenu = _weaponSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		//GetTree().CurrentScene.AddChild(_weaponMenu);
		//
		//// Create listener for confirm button to be clicked
		//_weaponMenu.WeaponConfirmed += OnWeaponConfirmed;
		//
		//// Show menu
		//_weaponMenu.Open();
	//}
	//
	////Listens for WeaponConfirmed from WeaponSelectionMenu
	////This receives weapon scene through the signal and equips it to the towership
	////private void OnWeaponConfirmed(PackedScene weaponScene)
	//private void OnWeaponConfirmed(PackedScene weaponScene)
	//{
		//TowerShip1 towerShip = GetNode<TowerShip1>("/root/main/TowerShip1");
		//if (towerShip == null) return;
//
		//towerShip.EquipWeapon(weaponScene);
//
		//_fighterMenu = _fighterSelectionMenuScene.Instantiate<WeaponSelectionMenu>();
		//GetTree().CurrentScene.AddChild(_fighterMenu);
//
		//_fighterMenu.WeaponConfirmed += OnFighterWeaponConfirmed;
		//_fighterMenu.Open();
	//}
//
	//private void OnFighterWeaponConfirmed(PackedScene weaponScene)
	//{
		//Fighter fighter = GetNode<Fighter>("/root/main/Fighter");
		//if (fighter == null)
		//{
			//GD.PrintErr("Fighter not found!");
			//return;
		//}
//
		//fighter.EquipWeapon(weaponScene);
		//GD.Print("Fighter weapon equipped successfully");
//
		//var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		//menuMusic?.Stop();
//
////USE THIS LINE FOR DEBUGGING
		//LoadLevel(3);
//
		//var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
		//if (fightMusic != null && !fightMusic.Playing) fightMusic.Play();
	//}
//
//
//
	//private void LoadLevel(int levelIndex)
	//{		
		//int sceneArrayIndex = levelIndex - 1;
		//
		////check to make sure levels are in bounds of the array
		//if (sceneArrayIndex < 0 || sceneArrayIndex >= LevelScenes.Length)
		//{
			//GD.PrintErr($"Level index {levelIndex} out of bounds!");
			//return;
		//}
		//
		////// Clear current level
		//foreach (Node child in _levelRoot.GetChildren())
		//{
			//child.QueueFree();
		//}
		//
		//// Load new level
		//Node newLevel = LevelScenes[sceneArrayIndex].Instantiate<Node>();
		//_levelRoot.AddChild(newLevel);
		//_currentLevelInstance = newLevel;
		//_currentLevelIndex = levelIndex;
		//
		//GD.Print($"Level {levelIndex} loaded successfully");
	//}
	//
	//public void LoadNextLevel()
	//{
		//GD.Print("LoadNextLevel() called");
		//int nextLevel = _currentLevelIndex + 1;
		//LoadLevel(nextLevel);
	//}
	//
	//public void RestartLevel()
	//{
		//LoadLevel(_currentLevelIndex);
	//}
	//
	//public void ReturnToMenu()
	//{
		//GD.Print("ReturnToMenu() called");
		////Using QueueFree clear each child in LevelRoot
		//foreach (Node child in _levelRoot.GetChildren())
			//child.QueueFree();
		//
		//_currentLevelIndex = 0;
		//
		//if (_menuUi != null)
		////Set menu to visible
			//_menuUi.Visible = true;
		//Global.Instance.XPCurrent = 0;
		//Global.Instance.EmitSignal(nameof(Global.XPChanged), Global.Instance.XPCurrent, Global.Instance.XPMaxForLevelUp);
	//}
//
//
//}
using Godot;
using System;

public partial class GameController : Node
{
	[Export] public PackedScene[] LevelScenes { get; set; }

	private int _currentLevelIndex;
	private Node _levelRoot;
	private BasicUi _ui;

	private PackedScene _towerMenuScene;
	private PackedScene _fighterMenuScene;

	private WeaponSelectionMenu _towerMenuInstance;
	private WeaponSelectionMenu _fighterMenuInstance;

	public override void _Ready()
	{
		_currentLevelIndex = 0;

		_levelRoot = GetNode<Node>("../LevelRoot");
		_ui = GetNode<BasicUi>("../BasicUI");

		if (_ui != null)
		{
			_ui.StartGame += StartGame;
			_ui.ReturnToMenu += ReturnToMenu;
		}

		// Load menu scenes once
		_towerMenuScene = GD.Load<PackedScene>("res://scenes/UI/WeaponSelectionMenu.tscn");
		_fighterMenuScene = GD.Load<PackedScene>("res://scenes/UI/FighterSelectionMenu.tscn");
	}

	public void StartGame()
	{
		GD.Print("StartGame() called");

		// (Optional) hide menu UI while selecting weapons
		if (_ui != null) _ui.Visible = false;

		OpenTowerWeaponMenu();
	}

	private void OpenTowerWeaponMenu()
	{
		// cleanup in case something already exists
		_towerMenuInstance?.QueueFree();

		_towerMenuInstance = _towerMenuScene.Instantiate<WeaponSelectionMenu>();
		GetTree().CurrentScene.AddChild(_towerMenuInstance);

		_towerMenuInstance.WeaponConfirmed += OnTowerWeaponConfirmed;
		_towerMenuInstance.Open();
	}

	private void OnTowerWeaponConfirmed(PackedScene weaponScene)
	{
		// Always resolve nodes relative to CurrentScene (reload-safe)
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

		// FighterSelectionMenu is a PackedScene but it still instantiates WeaponSelectionMenu type in your code.
		// If FighterSelectionMenu is a different script type, change the generic type accordingly.
		_fighterMenuInstance = _fighterMenuScene.Instantiate<WeaponSelectionMenu>();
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

		// Start level (use 1 for normal, or 3 if debugging)
		LoadLevel(1);
		// LoadLevel(3); // debug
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

	public void RestartLevel()
	{
		GD.Print("RestartLevel()");
		Global.Instance.XPCurrent = 0;
		GetTree().ReloadCurrentScene();
	}

	public void ReturnToMenu()
	{
		GD.Print("ReturnToMenu()");
		Global.Instance.XPCurrent = 0;
		GetTree().ReloadCurrentScene();
	}
}
