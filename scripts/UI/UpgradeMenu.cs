using Godot;
using System;
using System.Collections.Generic;
using System.Reflection;

public partial class UpgradeMenu : Control
{
	private string _upgradeTitle;
	private string _upgradeText;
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

	private string _selected = "";
	public override void _Ready()
	{
		focusButton.GrabFocus();
		GetTree().Paused = true;

		List<AllTypeUpgrade> upgrades = new List<AllTypeUpgrade>();

		// Type upgrades
		// This class is used to upgrade all of a certain type of thing. Ex: All MachineGun bullet damage or all auto cannon fire rate
		// Constructor: (title, description, increaseAmount, towerVariable, fighterVariable)

		/*
		AllTypeUpgrade BulDmgAutoUpgrade = new AllTypeUpgrade(
			"Auto Cannon bullet damage increase.",
			"Upgrades the damage\n for all Auto Cannons.",
			4f,
			Global.Instance.BulDmgAutoTower,
			Global.Instance.BulDmgAutoFighter
		);

		// Add upgrade to list index [0]
		upgrades.Add(BulDmgAutoUpgrade);



		AllTypeUpgrade BulDmgLaserUpgrade = new AllTypeUpgrade(
		"Laser Beam\ndamage increase.",
		"Upgrades the damage\nfor all Lasers.",
		4f,
		Global.Instance.BulDmgLaserTower,
		Global.Instance.BulDmgLaserFighter
		);

		// Add upgrade to list index [1]
		upgrades.Add(BulDmgLaserUpgrade);

		AllTypeUpgrade BulDmgMachineUpgrade = new AllTypeUpgrade(
		"Machine Gun damage increase.",
		"Upgrades the damage\nfor all Machine Guns.",
		4f,
		Global.Instance.BulDmgMachineTower,
		Global.Instance.BulDmgMachineFighter
		);

		// Add upgrade to list index [2]
		upgrades.Add(BulDmgMachineUpgrade);


		AllTypeUpgrade FireRateMachineUpgrade = new AllTypeUpgrade(
		"Machine Gun fire rate increase.",
		"Upgrades the fire rate\nfor all Machine Guns.",
		4f,
		Global.Instance.FireRateMachineTower,
		Global.Instance.FireRateMachineFighter
		);

		// Add upgrade to list index [3]
		upgrades.Add(FireRateMachineUpgrade);

		AllTypeUpgrade FireRateAutoUpgrade = new AllTypeUpgrade(
			"Auto Cannon fire rate increase. ",
			"Upgrades the fire rate\nfor all Auto Cannons.",
			4f,
			Global.Instance.FireRateAutoTower,
			Global.Instance.FireRateAutoFighter
		);

		// Add upgrade to list index [4]
		upgrades.Add(FireRateAutoUpgrade);



		AllTypeUpgrade FireRateLaserUpgrade = new AllTypeUpgrade(
		"Laser Beam fire rate increase.",
		"Upgrades the fire rate for all Lasers.",
		4f,
		Global.Instance.FireRateLaserTower,
		Global.Instance.FireRateLaserFighter
		);

		// Add upgrade to list index [5]
		upgrades.Add(FireRateLaserUpgrade);
		*/


		


		// new random number generator
		Random random = new Random();

		// Replace this with the # of upgrade methods
		int upperBound = 6;

		// random number between 0 and 3, non-inclusive
		int randNum1 = random.Next(0, upperBound);
		int randNum2 = random.Next(0, upperBound);
		int randNum3 = random.Next(0, upperBound);

		// Set the labels to the appropraite upgrade
		// Label group 1
		Title1.Text = upgrades[randNum1].Title;
		Description1.Text = upgrades[randNum1].Description;

		// Label group 2
		Title2.Text = upgrades[randNum2].Title;
		Description2.Text = upgrades[randNum2].Description;

		// Label group 3
		Title3.Text = upgrades[randNum3].Title;
		Description3.Text = upgrades[randNum3].Description;
















		/* Pseudocode
		

		random number generated from 1 to the number of methods
		stored in variable

		another number generated
		stored in variable

		another number generated
		stored in variable

		upgrades are stored in objects
		object.title = title
		object.description = description
		object.upgrade = upgrade method

		Example object:
		Upgrade BulDmgMachineGun
		BulDmgMachineGun.Title = "Machine Gun bullet damage increase."
		BulDmgMachineGun.Desc = "Upgrades the damage for all machine guns."
		BulDmgMachineGun.Method(){
			Global.Instance.BulDmgMachineGunFighter += BulDmgMachineGunIncrease
			Global.Instance.BulDmgMachineGunTower += BulDmgMachineGunIncrease
		}

		use an array of the Upgrade Objects to select from



		button1.Title = array[RandomNumber1].title
		button1.desc = array[RandomNumber1].desc
		button1.method = array[RandomNumber1].upgradeMethod

		each number cooresponds to titles and descriptions
		if first number is 1,
		button 1 title is equal to object.title







		*/
	}

	public void OnUpgrade1Pressed()
	{
		_upgrade2.ButtonPressed = false;
		_upgrade3.ButtonPressed = false;
		_selected = "1";
	}
	public void OnUpgrade2Pressed()
	{
		_upgrade1.ButtonPressed = false;
		_upgrade3.ButtonPressed = false;
		_selected = "2";
	
	}
	public void OnUpgrade3Pressed()
	{
		_upgrade2.ButtonPressed = false;
		_upgrade1.ButtonPressed = false;
		_selected = "3";
	
	}

	public void OnConfirmPressed()
	{
		QueueFree();
		GetTree().Paused = false;
	}
}

	/*

	Pseudocode:
	When menu opens, pause game
	need to randomly select an upgrade to display on each button
	if one button is selected, should show that it's toggled and should also deselect the other two buttons
	when confirm is clicked, upgrade is applied and game resumes

	functions:
	list of upgrade methods and text to go with


/*
	/****************************************** UPGRADES PEOPLE, UPGRADES ******************************************
	// Machine Gun Damage Upgrade
	public void BulDmgUpgradeMachineGuns(Button button)
	{
		string Title = "Machine Gun Damage Increase";
		string Description = $"Increases Machine Gun damage by {AllMachineUpgradeNum}";
		if (button == _upgrade1)
		{

		}
		else if (button == _upgrade2)
		{
			Title2.Text = Title;
			Description2.Text = Description;
		}
		else if (button == _upgrade3)
		{
			Title3.Text = Title;
			Description3.Text = Description;
		}
		Global.Instance.BulDmgMachineFighter += AllMachineUpgradeNum;
		Global.Instance.BulDmgMachineTower += AllMachineUpgradeNum;
	}

	// AutoCannon damage upgrade
		public void BulDmgUpgradeAutoCannons(Button button)
	{
		string Title = "Auto Cannon Damage Increase";
		string Description = $"Increases Auto Cannon damage by {AllMachineUpgradeNum}";
		if (button == _upgrade1)
		{
			Title1.Text = Title;
			Description1.Text = Description;
		}
		else if (button == _upgrade2)
		{
			Title2.Text = Title;
			Description2.Text = Description;
		}
		else if (button == _upgrade3)
		{
			Title3.Text = Title;
			Description3.Text = Description;
		}
		Global.Instance.BulDmgAutoFighter += AllAutoUpgradeNum;
		Global.Instance.BulDmgAutoTower += AllAutoUpgradeNum;
	}
}
*/
