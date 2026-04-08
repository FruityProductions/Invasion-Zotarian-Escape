using Godot;
using System;
using System.Collections.Generic;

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
	[Export] public PackedScene AutoTowerScene;
	[Export] public PackedScene MachineTowerScene;
	[Export] public PackedScene LaserTowerScene;
	[Export] public PackedScene ShockwaveScene;
	[Export] public TextureRect Icon1;
	[Export] public TextureRect Icon2;
	[Export] public TextureRect Icon3;
	[Export] public MarginContainer UpgradeSection1;
	[Export] public MarginContainer UpgradeSection2;
	[Export] public MarginContainer UpgradeSection3;
	private GameController _gameController;
	private int _numSelected = 0;
	private bool _towerSlotUpgradePicked = false;
	private PackedScene _selectedWeaponScene;
	private Upgrade towerSlot1;
	private Upgrade towerSlot2;
	private Upgrade towerSlot3;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetTree().Paused = true;
		_gameController = GetNode<GameController>("/root/main/GameController");
		TowerShip1 tower = GetTree().CurrentScene.GetNode<TowerShip1>("TowerShip1");

		if (tower.turretCount > 3)
		{
			DeleteChildren(UpgradeSection1);
		}
		else
		{
			Title1.Text = "Colony Ship Turret Slot";
			Icon1.Texture = GD.Load<Texture2D>("res://assets/Icons/SlotUpgrade.png");
			Description1.Text = "Adds another turret type to the Colony Ship.";
		}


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

// Recursive function to delete all children of a node. Very easy, very beautiful.
public void DeleteChildren(Node node)
	{
		if (node.GetChildCount() > 0)
		{
			var children = node.GetChildren();
			foreach (var child in children)
			{
				DeleteChildren(child);
			}
		}
		node.QueueFree();
	}


#region OnTowerSlotIncrease
public void OnTowerSlotIncrease()
	{
		// List of all possible tower upgrades
		List<Upgrade> possibleTowerSlots = new List<Upgrade>();
		possibleTowerSlots.Add(new AutoTowerUpgrade());
		possibleTowerSlots.Add(new MachineTowerUpgrade());
		possibleTowerSlots.Add(new LaserTowerUpgrade());
		

		// Checking the upgrades in global. If one matches the possible slot upgrades, we remove it from the possible tower upgrades
		foreach (Upgrade equippedUpgrade in Global.Instance.Upgrades)
		{
			for(int i = 0; i < possibleTowerSlots.Count; i++)
			{
				if (equippedUpgrade.Title == possibleTowerSlots[i].Title)
				{
					possibleTowerSlots.Remove(possibleTowerSlots[i]);
				}
			}
		}

		// Here, we should now have a list of upgrades that we don't already have.
		foreach (var upgrade in possibleTowerSlots)
		{
			GD.Print(upgrade.Title);
		}


		// Remove the options that we already have on the tower
		if (possibleTowerSlots.Count == 1)
		{
			// Grab all children of upgrade sections 2 and 3 and remove them
			DeleteChildren(UpgradeSection2);
			DeleteChildren(UpgradeSection3);

		}
		else if (possibleTowerSlots.Count == 2)
		{
			DeleteChildren(UpgradeSection3);
			// Grab all children of upgrade section 3 and remove them
		}



		// Remove extra tower slots as needed. 




		// Descriptions for Tower Turret selection
		MainTitle.Text = "Select a turret for the colony ship.";

		// if we have 1 or more possible upgrades, we set the first section's descriptions to the first upgrade in the list
		if (possibleTowerSlots.Count >= 1)
		{
			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title1.Text = possibleTowerSlots[0].Title;
			possibleTowerSlots[0].GetDescription(); // this line updates the decsription before getting it
			Description1.Text = possibleTowerSlots[0].Description;
			Icon1.Texture = GD.Load<Texture2D>(possibleTowerSlots[0].GetIconLocationString()); // Setting the icon texture to equal the location string in the upgrade
			towerSlot1 = possibleTowerSlots[0];
		}

		// if we have 2 or more, we set the second upgrade menu item's text to equal the second upgrade in the list
		if (possibleTowerSlots.Count >= 2)
		{
			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title2.Text = possibleTowerSlots[1].Title;
			possibleTowerSlots[1].GetDescription(); // this line updates the decsription before getting it
			Description2.Text = possibleTowerSlots[1].Description;
			Icon2.Texture = GD.Load<Texture2D>(possibleTowerSlots[1].GetIconLocationString()); // Setting the icon texture to equal the location string in the upgrade
			towerSlot2 = possibleTowerSlots[1];
		}

		// Same thing as the previous two
		if (possibleTowerSlots.Count == 3)
		{
			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title3.Text = possibleTowerSlots[2].Title;
			possibleTowerSlots[2].GetDescription(); // this line updates the decsription before getting it
			Description3.Text = possibleTowerSlots[2].Description;
			Icon3.Texture = GD.Load<Texture2D>(possibleTowerSlots[2].GetIconLocationString()); // Setting the icon texture to equal the location string in the upgrade
			towerSlot3 = possibleTowerSlots[2];
		}
	}
#endregion

	public void OnUpgrade1Pressed()
	{
		if (IsInstanceValid(_upgrade2)) _upgrade2.ButtonPressed = false;
		if (IsInstanceValid(_upgrade3)) _upgrade3.ButtonPressed = false;
		_numSelected = 1;
	}
	public void OnUpgrade2Pressed()
	{
		if (IsInstanceValid(_upgrade1)) _upgrade1.ButtonPressed = false;
		if (IsInstanceValid(_upgrade3)) _upgrade3.ButtonPressed = false;
		_numSelected = 2;
	
	}
	public void OnUpgrade3Pressed()
	{
		if (IsInstanceValid(_upgrade2)) _upgrade2.ButtonPressed = false;
		if (IsInstanceValid(_upgrade1)) _upgrade1.ButtonPressed = false;
		_numSelected = 3;
	
	}
	
	public PackedScene GetTurretSceneFromUpgrade(Upgrade upgrade)
	{
		// if the upgrade is a missile launcher, return the missle launcher scene
		if (upgrade.Title == "Colony Ship Missile Launcher")
		{
			return AutoTowerScene;
		}

		// if the upgrade is a machine gun, return the machine gun scene
		else if (upgrade.Title == "Colony Ship Machine Gun")
		{
			return MachineTowerScene;
		}

		// same song and dance but for laser
		else if (upgrade.Title == "Colony Ship Laser Beam")
		{
			return LaserTowerScene;
		}

		else
		{
			GD.PrintErr("TOWER WEAPON NOT ADDED CORRECTLY");
			return AutoTowerScene;
		}
	}

	public void OnConfirmPressed()
	{
		if (_numSelected != 0)
		{
			// ****************************** Tower slot add selection logic ******************************
			if (_towerSlotUpgradePicked)
			{
				GD.Print("Slot upgrade hit");
				if (_numSelected == 1)
				{
					towerSlot1.Level = 1;
					Global.Instance.Upgrades.Add(towerSlot1);
					_selectedWeaponScene = GetTurretSceneFromUpgrade(towerSlot1);
				}
				else if (_numSelected == 2)
				{
					towerSlot2.Level = 1;
					Global.Instance.Upgrades.Add(towerSlot2);
					_selectedWeaponScene = GetTurretSceneFromUpgrade(towerSlot2);	
				}
				else if (_numSelected == 3)
				{
					towerSlot3.Level = 1;
					Global.Instance.Upgrades.Add(towerSlot3);
					_selectedWeaponScene = GetTurretSceneFromUpgrade(towerSlot3);
				}
				TowerShip1 tower = GetTree().CurrentScene.GetNode<TowerShip1>("TowerShip1");
				tower.EquipWeapon(_selectedWeaponScene);
				_gameController.LoadNextLevel();
				QueueFree();
				GetTree().Paused = false;
			}

			// if we selected 1 and we haven't started the tower slot upgrade process we will change the menu and make sure we don't come back to it
			if (_numSelected == 1 && !_towerSlotUpgradePicked)
			{
				_towerSlotUpgradePicked = true;
				_numSelected = 0;
				OnTowerSlotIncrease();
			}

			// ****************************** Health upgrade selected ******************************
			else if (_numSelected == 2 && !_towerSlotUpgradePicked)
			{
				// grabbing the tower ship and adding the health to  it. Super simple
				TowerShip1 tower = GetTree().CurrentScene.GetNode<TowerShip1>("TowerShip1");
				float maxHealth = tower.MaxHealth;
				tower.currentHealth += maxHealth*0.4f;
				
				// If we go over the max health, we will set the current health to be the max health
				if (tower.currentHealth > tower.MaxHealth)
				{
					tower.currentHealth = tower.MaxHealth;
				}
				
				tower.UpdateHealthBar();

				_gameController.LoadNextLevel();
				QueueFree();
				GetTree().Paused = false;
			}

			// ****************************** Shockwave add selected ******************************
			else if (_numSelected == 3 && !_towerSlotUpgradePicked)
			{
				// If they don't have a shockwave upgrade, add it
				if (!Global.Instance.ShockwaveUpgrade)
				{
					TowerShip1 tower = GetTree().CurrentScene.GetNode<TowerShip1>("TowerShip1");
					Global.Instance.ShockwaveUpgrade = true;
					Shockwave shockwave = ShockwaveScene.Instantiate<Shockwave>();
					GetTree().CurrentScene.AddChild(shockwave);
					shockwave.GlobalPosition = tower.GlobalPosition;
					BasicUi ui = GetTree().CurrentScene.GetNode<BasicUi>("BasicUI");
					ui.AddShockwave();			
				}

				// If the player has the upgrade, give them 3 extra charges
				else
				{
					Shockwave shockwave = GetTree().CurrentScene.GetNode<Shockwave>("Shockwave");
					shockwave.ShockwaveCount += 3;
				}

				_gameController.LoadNextLevel();
				QueueFree();
				GetTree().Paused = false;
			}
		}
	}
}
