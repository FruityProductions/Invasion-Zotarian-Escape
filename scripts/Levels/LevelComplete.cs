using Godot;
using System;

public partial class LevelComplete : CanvasLayer
{
	[Export] public Label MainTitle;
	[Export] public Label Title1;
	[Export] public Label Description1;
	[Export] public Label Title2;
	[Export] public Label Description2;
	[Export] public Label Title3;
	[Export] public Label Description3;
	[Export] public Button _upgrade1;
	[Export] public Button _upgrade2;
	[Export] public Button _upgrade3;
	[Export] Button focusButton {get; set;}
	[Export] public PackedScene TowerWeapon1Scene;
	[Export] public PackedScene TowerWeapon2Scene;
	[Export] public PackedScene TowerWeapon3Scene;
	[Export] public TextureRect Icon1;
	[Export] public TextureRect Icon2;
	[Export] public TextureRect Icon3;
	private GameController _gameController;
	private Button _nextLevelButton;
	private int _numSelected;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_nextLevelButton = GetNode<Button>("NextLevelButton");
		_gameController = GetNode<GameController>("/root/main/GameController");
		_nextLevelButton.Pressed += OnNextLevelButtonPressed;




		/*
		Title1.Text = "Missile Launcher";
		Icon1.Texture = GD.Load<Texture2D>("res://assets/RedShipsAndWeapons/space_breaker_asset/Weapons/Medium/Missile/turret_03_mk3.png");
		Description1.Text = "Low fire rate. High damage.";


		Title2.Text = "Machine Gun";
		Description2.Text = "High fire rate. Low damage.";
		Icon2.Texture = GD.Load<Texture2D>("res://assets/RedShipsAndWeapons/space_breaker_asset/Weapons/Medium/Cannon/turret_01_mk3.png");


		Title3.Text = "Laser Cannon";
		Description3.Text = "Fast Line attack. Low damage";
		Icon3.Texture = GD.Load<Texture2D>("res://assets/RedShipsAndWeapons/space_breaker_asset/Weapons/Medium/Laser/turret_02_mk3.png");
		*/


		













	}


	public void OnTowerSlotIncrease()
	{
		// Descriptions for Tower Turret selection
		MainTitle.Text = "Select a turret for the colony ship.";

		Title1.Text = "Missile Launcher";
		Icon1.Texture = GD.Load<Texture2D>("res://assets/RedShipsAndWeapons/space_breaker_asset/Weapons/Medium/Missile/turret_03_mk3.png");
		Description1.Text = "Low fire rate. High damage.";


		Title2.Text = "Machine Gun";
		Description2.Text = "High fire rate. Low damage.";
		Icon2.Texture = GD.Load<Texture2D>("res://assets/RedShipsAndWeapons/space_breaker_asset/Weapons/Medium/Cannon/turret_01_mk3.png");


		Title3.Text = "Laser Cannon";
		Description3.Text = "Fast Line attack. Low damage";
		Icon3.Texture = GD.Load<Texture2D>("res://assets/RedShipsAndWeapons/space_breaker_asset/Weapons/Medium/Laser/turret_02_mk3.png");
	}

	public void OnUpgrade1Pressed()
	{
		_upgrade2.ButtonPressed = false;
		_upgrade3.ButtonPressed = false;
		_numSelected = 1;
	}
	public void OnUpgrade2Pressed()
	{
		_upgrade1.ButtonPressed = false;
		_upgrade3.ButtonPressed = false;
		_numSelected = 2;
	
	}
	public void OnUpgrade3Pressed()
	{
		_upgrade2.ButtonPressed = false;
		_upgrade1.ButtonPressed = false;
		_numSelected = 3;
	
	}
	
	public void OnNextLevelButtonPressed()
	{


		_gameController.LoadNextLevel();
		QueueFree();
	}
}
