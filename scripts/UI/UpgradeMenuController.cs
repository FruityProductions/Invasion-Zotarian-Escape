using Godot;
using System;
using System.Collections.Generic;

public partial class UpgradeMenuController : Control
{
	private Button upgrade1;
	private Button upgrade2;
	private Button upgrade3;

	private Label title1;
	private Label desc1;

	private Label title2;
	private Label desc2;

	private Label title3;
	private Label desc3;

	private Upgrade upgradeChoice1;
	private Upgrade upgradeChoice2;
	private Upgrade upgradeChoice3;

	public override void _Ready()
	{
		ProcessMode = Node.ProcessModeEnum.WhenPaused;

		GD.Print("Upgrade menu controller started");


		// BUTTONS
		upgrade1 = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1");
		upgrade2 = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2");
		upgrade3 = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3");

		// LABELS
		title1 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1/MarginContainer/VBoxContainer/Title1");
		desc1  = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection1/Upgrade1/MarginContainer/VBoxContainer/Description1");

		title2 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2/MarginContainer/VBoxContainer/Title2");
		desc2  = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection2/Upgrade2/MarginContainer/VBoxContainer/Description2");

		title3 = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3/MarginContainer/VBoxContainer/Title3");
		desc3  = GetNode<Label>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/UpgradeSection3/Upgrade3/MarginContainer/VBoxContainer/Description3");

		List<Upgrade> pool = CreateUpgradePool();

		Random rng = new Random();

		upgradeChoice1 = pool[rng.Next(pool.Count)];
		upgradeChoice2 = pool[rng.Next(pool.Count)];
		upgradeChoice3 = pool[rng.Next(pool.Count)];

		title1.Text = upgradeChoice1.Title;
		desc1.Text  = upgradeChoice1.Description;

		title2.Text = upgradeChoice2.Title;
		desc2.Text  = upgradeChoice2.Description;

		title3.Text = upgradeChoice3.Title;
		desc3.Text  = upgradeChoice3.Description;

		upgrade1.Pressed += () =>
		{
			GD.Print("Upgrade 1 button pressed");
			ApplyUpgrade(upgradeChoice1);
		};

		upgrade2.Pressed += () =>
		{
			GD.Print("Upgrade 2 button pressed");
			ApplyUpgrade(upgradeChoice2);
		};

		upgrade3.Pressed += () =>
		{
			GD.Print("Upgrade 3 button pressed");
			ApplyUpgrade(upgradeChoice3);
		};
	}

	private List<Upgrade> CreateUpgradePool()
	{
		List<Upgrade> upgrades = new();

		upgrades.Add(new Upgrade(
			"Auto Cannon Damage",
			"Increase auto cannon damage +4",
			() => Global.Instance.BulDmgAutoTower += 4
		));

		upgrades.Add(new Upgrade(
			"Laser Damage",
			"Increase laser damage +4",
			() => Global.Instance.BulDmgLaserTower += 4
		));

		upgrades.Add(new Upgrade(
			"Machine Gun Damage",
			"Increase machine gun damage +4",
			() => Global.Instance.BulDmgMachineTower += 4
		));

		upgrades.Add(new Upgrade(
			"Machine Gun Fire Rate",
			"Increase machine gun fire rate",
			() => Global.Instance.FireRateMachineTower += 0.2f
		));

		upgrades.Add(new Upgrade(
			"Auto Cannon Fire Rate",
			"Increase auto cannon fire rate",
			() => Global.Instance.FireRateAutoTower += 0.2f
		));

		upgrades.Add(new Upgrade(
			"Laser Fire Rate",
			"Increase laser fire rate",
			() => Global.Instance.FireRateLaserTower += 0.2f
		));

		return upgrades;
	}


	private void ApplyUpgrade(Upgrade upgrade)
	{
		GD.Print("===============APPLY UPGRADE HIT==================");
		GD.Print("Applying upgrade: " + upgrade.Title);

		// Apply upgrade
		upgrade.Apply.Invoke();

		// Print weapon stats after upgrade
		GD.Print("Auto Cannon Damage: ", Global.Instance.BulDmgAutoTower);
		GD.Print("Machine Gun Damage: ", Global.Instance.BulDmgMachineTower);
		GD.Print("Laser Damage: ", Global.Instance.BulDmgLaserTower);

		GD.Print("Auto Cannon Fire Rate: ", Global.Instance.FireRateAutoTower);
		GD.Print("Machine Gun Fire Rate: ", Global.Instance.FireRateMachineTower);
		GD.Print("Laser Fire Rate: ", Global.Instance.FireRateLaserTower);

		GD.Print("=================================");

		CloseMenu();
	}


	private void CloseMenu()
	{
		GetTree().Paused = false;

		var ui = GetNode<BasicUi>("/root/main/BasicUI");
		ui.MenuClosed();

		QueueFree();
	}
}
