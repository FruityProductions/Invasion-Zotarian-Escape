using Godot;
using System;
using System.Reflection;

public partial class UpgradeSelectionMenu : Control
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
	[Export] private float AllMachineUpgradeNum = 5f;
	[Export] private float AllAutoUpgradeNum = 10f;

	public override void _Ready()
	{
		// _upgrade1 = GetNode<Button>("../UpgradeMenu/MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1");
		// _upgrade2 = GetNode<Button>("../UpgradeMenu/MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2");
		// _upgrade3 = GetNode<Button>("../UpgradeMenu/MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3");

		// Title1 = _upgrade1.GetNode<Label>("MarginContainer/VBoxContainer/Title1");
		// Title2 = _upgrade2.GetNode<Label>("MarginContainer/VBoxContainer/Title2");
		// Title3 = _upgrade3.GetNode<Label>("MarginContainer/VBoxContainer/Title3");

		// Description1 = _upgrade1.GetNode<Label>("MarginContainer/VBoxContainer/Description1");
		// Description2 = _upgrade2.GetNode<Label>("MarginContainer/VBoxContainer/Description2");
		// Description3 = _upgrade3.GetNode<Label>("MarginContainer/VBoxContainer/Description3");

		GetTree().Paused = true;

		// new random number generator
		Random random = new Random();

		// Replace this with the # of upgrade methods
		int upperBound = 3;

		// random number between 1 and 3, non-inclusive
		int num1 = random.Next(1, upperBound);
		int num2 = random.Next(1, upperBound);
		int num3 = random.Next(1, upperBound);

		int[] numList = [num1, num2, num3];

		foreach (int num in numList)
		{
			if (num == 1)
			{
				
			}
		}
	}

	public void OnUpgrade1Pressed()
	{
		_upgrade2.ButtonPressed = false;
		_upgrade3.ButtonPressed = false;
	}
	public void OnUpgrade2Pressed()
	{
		_upgrade1.ButtonPressed = false;
		_upgrade3.ButtonPressed = false;	
	}
	public void OnUpgrade3Pressed()
	{
		_upgrade2.ButtonPressed = false;
		_upgrade1.ButtonPressed = false;	
	}

	public void OnConfirmPressed()
	{
		// Do things here
	}

	/*

	Pseudocode:
	When menu opens, pause game
	need to randomly select an upgrade to display on each button
	if one button is selected, should show that it's toggled and should also deselect the other two buttons
	when confirm is clicked, upgrade is applied and game resumes

	functions:
	list of upgrade methods and text to go with

	*/
	/****************************************** UPGRADES PEOPLE, UPGRADES ******************************************/
	// Machine Gun Damage Upgrade
	public void BulDmgUpgradeMachineGuns(Button button)
	{
		string Title = "Machine Gun Damage Increase";
		string Description = $"Increases Machine Gun damage by {AllMachineUpgradeNum}";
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
