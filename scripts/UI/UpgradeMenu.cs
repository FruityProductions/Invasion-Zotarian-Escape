using Godot;
using System;
using System.Collections.Generic;

public partial class UpgradeMenu : CanvasLayer
{
	private Label Title1;
	private Label Description1;
	private Label Title2;
	private Label Description2;
	private Label Title3;
	private Label Description3;

	private Button Upgrade1;
	private Button Upgrade2;
	private Button Upgrade3;
	private Button ConfirmButton;

	private Upgrade upgradeChoice1;
	private Upgrade upgradeChoice2;
	private Upgrade upgradeChoice3;

	private Upgrade selectedUpgrade;


	public override void _Ready()
	{
		GD.Print("===== UPGRADE MENU READY =====");
		GD.Print("Tree paused state: " + GetTree().Paused);
		GD.Print("Node path: " + GetPath());
		GD.Print("Process mode: " + ProcessMode);
		ProcessMode = Node.ProcessModeEnum.Always;
		// LABELS
		Title1 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1/MarginContainer/VBoxContainer/Title1");
		Description1 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1/MarginContainer/VBoxContainer/Description1");

		Title2 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2/MarginContainer/VBoxContainer/Title2");
		Description2 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2/MarginContainer/VBoxContainer/Description2");

		Title3 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3/MarginContainer/VBoxContainer/Title3");
		Description3 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3/MarginContainer/VBoxContainer/Description3");

		// BUTTONS
		Upgrade1 = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1");
		Upgrade2 = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2");
		Upgrade3 = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3");

		ConfirmButton = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/HBoxContainer/Confirm");

		GD.Print("Nodes retrieved successfully");

		List<Upgrade> upgrades = CreateUpgradePool();

		Random rng = new Random();

		upgradeChoice1 = upgrades[rng.Next(upgrades.Count)];
		upgradeChoice2 = upgrades[rng.Next(upgrades.Count)];
		upgradeChoice3 = upgrades[rng.Next(upgrades.Count)];

		Title1.Text = upgradeChoice1.Title;
		Description1.Text = upgradeChoice1.Description;

		Title2.Text = upgradeChoice2.Title;
		Description2.Text = upgradeChoice2.Description;

		Title3.Text = upgradeChoice3.Title;
		Description3.Text = upgradeChoice3.Description;

		Upgrade1.Pressed += () => SelectUpgrade(upgradeChoice1);
		Upgrade2.Pressed += () => SelectUpgrade(upgradeChoice2);
		Upgrade3.Pressed += () => SelectUpgrade(upgradeChoice3);

		ConfirmButton.Pressed += OnConfirmPressed;

		ConfirmButton.GrabFocus();

		GD.Print("UpgradeMenu _Ready END");
	}

	private List<Upgrade> CreateUpgradePool()
	{
		GD.Print("Creating upgrade pool");

		List<Upgrade> upgrades = new List<Upgrade>();

		upgrades.Add(new Upgrade(
			"Auto Cannon Damage",
			"Increase Auto Cannon damage +4",
			() => Global.Instance.BulDmgAutoTower += 4
		));

		upgrades.Add(new Upgrade(
			"Laser Damage",
			"Increase Laser damage +4",
			() => Global.Instance.BulDmgLaserTower += 4
		));

		upgrades.Add(new Upgrade(
			"Machine Gun Damage",
			"Increase Machine Gun damage +4",
			() => Global.Instance.BulDmgMachineTower += 4
		));

		upgrades.Add(new Upgrade(
			"Machine Gun Fire Rate",
			"Increase Machine Gun fire rate",
			() => Global.Instance.FireRateMachineTower += 0.2f
		));

		upgrades.Add(new Upgrade(
			"Auto Cannon Fire Rate",
			"Increase Auto Cannon fire rate",
			() => Global.Instance.FireRateAutoTower += 0.2f
		));

		upgrades.Add(new Upgrade(
			"Laser Fire Rate",
			"Increase Laser fire rate",
			() => Global.Instance.FireRateLaserTower += 0.2f
		));

		GD.Print($"Upgrade pool created: {upgrades.Count}");

		return upgrades;
	}

	private void SelectUpgrade(Upgrade upgrade)
	{
		selectedUpgrade = upgrade;
		GD.Print("Upgrade selected: " + upgrade.Title);
	}

	private void OnConfirmPressed()
	{
		if (selectedUpgrade != null)
		{
					// Print weapon stats after upgrade
		GD.Print("Auto Cannon Damage: ", Global.Instance.BulDmgAutoTower);
		GD.Print("Machine Gun Damage: ", Global.Instance.BulDmgMachineTower);
		GD.Print("Laser Damage: ", Global.Instance.BulDmgLaserTower);

		GD.Print("Auto Cannon Fire Rate: ", Global.Instance.FireRateAutoTower);
		GD.Print("Machine Gun Fire Rate: ", Global.Instance.FireRateMachineTower);
		GD.Print("Laser Fire Rate: ", Global.Instance.FireRateLaserTower);

		GD.Print("=================================");
			GD.Print("Applying upgrade: " + selectedUpgrade.Title);
			selectedUpgrade.Apply.Invoke();
		}

		GetTree().Paused = false;

		var ui = GetNode<BasicUi>("/root/main/BasicUI");
		ui.MenuClosed();

		QueueFree();
	}
}
