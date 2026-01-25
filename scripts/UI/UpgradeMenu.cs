using Godot;
using System;

public partial class UpgradeMenu : Control
{
	private string _upgradeTitle;
	private string _upgradeText;
	private Button _upgrade1;
	private Button _upgrade2;
	private Button _upgrade3;

    public override void _Ready()
    {
        _upgrade1 = GetNode<Button>("Upgrade1");
        _upgrade2 = GetNode<Button>("Upgrade2");
        _upgrade3 = GetNode<Button>("Upgrade3");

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
	public void BulDmgUpgradeMachineGun(Button button)
	{
		
		Global.Instance.BulDmgMachineGun += 5;
	}
}
