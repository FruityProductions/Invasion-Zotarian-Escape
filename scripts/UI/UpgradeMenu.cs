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
	private int _num1;
	private int _num2;
	private int _num3;
	private int _numSelected;
	public override void _Ready()
	{
		// grabbing focus for controller support
		focusButton.GrabFocus();

		// Pausing the game during upgrade menu
		GetTree().Paused = true;

		// Random Number generator
		Random rand = new Random();

		/*
		Using the global list of upgrades, we need to pick 3 random upgrades.
		If the list is shorter than 3, we give them a health boost or a passive
		Ideally, the player will have a fighter upgrade at the very beginning, 
		Upgrades[0] will always be the dash and Upgrade[1] will always be the fighter upgrade

		*/

		// if the array is only 2 long (length before getting tower ship turret)
		if (Global.Instance.Upgrades.Count == 2)
		{
			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title1.Text = Global.Instance.Upgrades[0].Title;
			Global.Instance.Upgrades[0].GetDescription(); // this line updates the decsription before getting it
			Description1.Text = Global.Instance.Upgrades[0].Description;

			// This block does the same as the previous
			Title2.Text = Global.Instance.Upgrades[1].Title;
			Global.Instance.Upgrades[1].GetDescription();
			Description2.Text = Global.Instance.Upgrades[1].Description;

			// Making a new health upgrade obj
			HealthIncrease healthIncrease = new HealthIncrease();
			Title3.Text = healthIncrease.Title;
			Description3.Text = healthIncrease.Description;

		}
		else if (Global.Instance.Upgrades.Count > 2)
		{
			// Getting the # of upgrades
			int UpgradeAmount = Global.Instance.Upgrades.Count;
			_num1 = rand.Next(0, UpgradeAmount);
			// do while loops to prevent duplicate responses
			do
			{
				_num2 = rand.Next(0, UpgradeAmount);
			}while (_num1 == _num2);
			
			do
			{
			_num3 = rand.Next(0, UpgradeAmount);
			}while (_num3==_num1 || _num3 == _num2);

			// Now that we have the random numbers, we can update the descriptions

			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title1.Text = Global.Instance.Upgrades[_num1].Title;
			Global.Instance.Upgrades[_num1].GetDescription(); // this line updates the decsription before getting it
			Description1.Text = Global.Instance.Upgrades[_num1].Description;

			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title2.Text = Global.Instance.Upgrades[_num2].Title;
			Global.Instance.Upgrades[_num2].GetDescription(); // this line updates the decsription before getting it
			Description2.Text = Global.Instance.Upgrades[_num2].Description;

			// Getting the title, setting the menu option 1's text equal to the description/title etc.
			Title3.Text = Global.Instance.Upgrades[_num3].Title;
			Global.Instance.Upgrades[_num3].GetDescription(); // this line updates the decsription before getting it
			Description3.Text = Global.Instance.Upgrades[_num3].Description;
		}

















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
		if (_numSelected == 1)
		{
			Global.Instance.Upgrades[_num1].ApplyUpgrade();
			Global.Instance.Upgrades[_num1].Level += 1;
		}
		if (_numSelected == 1)
		{
			Global.Instance.Upgrades[_num2].ApplyUpgrade();
			Global.Instance.Upgrades[_num2].Level += 1;
		}
		if (_numSelected == 1)
		{
			Global.Instance.Upgrades[_num3].ApplyUpgrade();
			Global.Instance.Upgrades[_num3].Level += 1;
		}
		
		GetTree().Paused = false;
		QueueFree();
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
