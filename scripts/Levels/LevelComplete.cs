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
	private int _numSelected = 0;
	private bool _towerSlotUpgradePicked = false;
	private PackedScene _selectedWeaponScene;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
		_gameController = GetNode<GameController>("/root/main/GameController");




		
		Title1.Text = "Colony Ship Turret Slot";
		Icon1.Texture = GD.Load<Texture2D>("res://assets/Icons/SlotUpgrade.png");
		Description1.Text = "Adds another turret to the Colony Ship.";


		Title2.Text = "Health Increase";
		Description2.Text = "Heal the colony ship by 40% of it's max health.";
		Icon2.Texture = GD.Load<Texture2D>("res://assets/Icons/HealthUpgrade.png");

		if (!Global.Instance.ShockwaveUpgrade)
		{
			Title3.Text = "Shockwave";
			Description3.Text = "Destroys all enemies on screen. Slow recharge";
			Icon3.Texture = GD.Load<Texture2D>("res://assets/Icons/Shockwave.png");
		}
		else
		{
			Title3.Text = "+3 Shockwave Charges";
			Description3.Text = "Adds 3 Shockwave charges";
			Icon3.Texture = GD.Load<Texture2D>("res://assets/Icons/Shockwave.png");

		}
		


		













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
	
	public void OnConfirmPressed()
	{
		if (_numSelected != 0)
		{
			// Tower slot upgrade selection logic
			if (_towerSlotUpgradePicked)
			{
				GD.Print("Slot upgrade hit");
				if (_numSelected == 1)
				{
					AutoTowerUpgrade upgrade = new AutoTowerUpgrade();
					upgrade.Level = 1;
					Global.Instance.Upgrades.Add(upgrade);
					_selectedWeaponScene = TowerWeapon1Scene;
				}
				else if (_numSelected == 2)
				{
					MachineTowerUpgrade upgrade = new MachineTowerUpgrade();
					upgrade.Level = 1;
					Global.Instance.Upgrades.Add(upgrade);	
					_selectedWeaponScene = TowerWeapon2Scene;	
					}
				else if (_numSelected == 3)
				{
					LaserTowerUpgrade upgrade = new LaserTowerUpgrade();
					upgrade.Level = 1;
					Global.Instance.Upgrades.Add(upgrade);
					_selectedWeaponScene = TowerWeapon3Scene;
				}
				TowerShip1 tower = GetTree().CurrentScene.GetNode<TowerShip1>("TowerShip1");
				tower.EquipWeapon(_selectedWeaponScene);
				_gameController.LoadNextLevel();
				QueueFree();
			}

			// if we selected 1 and we haven't started the tower slot upgrade process we will change the menu and make sure we don't come back to it
			if (_numSelected == 1 && !_towerSlotUpgradePicked)
			{
				_towerSlotUpgradePicked = true;
				_numSelected = 0;
				OnTowerSlotIncrease();
			}

			// Health upgrade selected
			else if (_numSelected == 2 && !_towerSlotUpgradePicked)
			{
				
				_gameController.LoadNextLevel();
				QueueFree();
			}
			// Shockwave add selected
			else if (_numSelected == 3 && !_towerSlotUpgradePicked)
			{
				
				_gameController.LoadNextLevel();
				QueueFree();
			}
		}
	}
}
