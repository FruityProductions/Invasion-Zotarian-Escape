using Godot;
using System;

[GlobalClass]
public partial class Global : Node
{
	//Listens for a method named XPChanged. Delegate ends with EventHandler and creates a signal named XPChanged
	//Any event that uses XPChanged must look like this
	//BasicUI calls OnXPChanged
	[Signal]
	public delegate void XPChangedEventHandler(float current, float max);

	public float XPCurrent = 0; 
	public float XPMaxForLevelUp = 100;
	public static Global Instance {get; private set;}

	[Export]
	public int XPTotal {get; set;}

	/********************************************* Bullet Damages *********************************************************/

	[Export] public float DashDamage {get; set;} = 10f;
	[Export] public float DashCooldown {get; set;} = 0.5f;

	// Bullet damage for the auto cannon bullets. BulDmg shorthand
	[Export] public float BulDmgAutoTower {get; set;} = 20f; //
	[Export] public float BulDmgAutoFighter {get; set;} = 20f; //

	// Laser damage for laser (called bullet for consistant naming convention)
	[Export] public float BulDmgLaserFighter {get; set;} = 10f; //
	[Export] public float BulDmgLaserTower {get; set;} = 10f; //

	// Bullet damage for the machine gun
	[Export] public float BulDmgMachineTower {get; set;} = 2.5f; //
	[Export] public float BulDmgMachineFighter {get; set;} = 2.5f; //



	/**************************************************** Fire Rates *****************************************************/
	[Export] public float FireRateAutoTower {get; set;} = 0.7f; //
	[Export] public float FireRateAutoFighter {get; set;} = 0.7f; //
	
	[Export] public float FireRateLaserTower {get; set;} = .50f; //
	[Export] public float FireRateLaserFighter {get; set;} = .50f; //
	
	[Export] public float FireRateMachineTower {get; set;} = 0.4f; //
	[Export] public float FireRateMachineFighter {get; set;} = 0.4f; //

	// ************************************Laser Variables **************************************************************/
	[Export] public float LaserDurationFighter {get; set;} = 0.15f;
	[Export] public float LaserPitchFighter {get; set;} = 2.0f;


	/******************************************* Enemy Health ************************************************************/
	[Export]
	public float SpiderHealth {get; set;} = 20f;
	[Export]
	public float AsteroidHealth {get; set;} = 20f;
	public float SmallAsteroidHealth {get; set;} = 5f;
	[Export]
	public float SpaceshipEnemyHealth {get; set; } = 500f;
	
	/****************************************** Enemy Speed ******************************************************************/
	[Export] public float SpaceshipEnemySpeed {get; set;} = 200f;
	[Export] public float SpiderEnemySpeed {get; set;} = 150f;
	[Export] public float AsteroidEnemySpeed {get; set;} = 150f;

	/*************************************** Controller settings *******************************/
	// This is to determine if the player is using controller or mouse/keyboard. True = controller, flase = mouse/keyboard
	[Export] public bool Controller = false;







	/***************************** Constructor allowing for use throughout game ****************************************/
	public override void _Ready()
	{
		Instance = this;
	}
	
	/* ******************************** AddXP method so scrap from any enemy can be collected *******************************************/
	public void AddXP(float amount)
	{
		GD.Print("XP added, XPChanged emitted");

		XPCurrent += amount;
		//Mathf.Min prevents the current value from exceeding the max value
		// XPCurrent = Mathf.Min(XPCurrent, XPMaxForLevelUp); - I am pretty sure this line was preventing levelups to happen -Laura
		//XPChanged is signal at top of this class/OnXPChanged is in BasicUI is called. XPCurrent will be increased in BasicUI
		EmitSignal(nameof(XPChanged), XPCurrent, XPMaxForLevelUp);
	}

	public void ResetUpgrades()
	{
		// Damage
		BulDmgAutoTower = 20f;
		BulDmgLaserTower = 10f;
		BulDmgMachineTower = 2.5f;

		// Fire rate
		FireRateAutoTower = .7f;
		FireRateLaserTower = .50f;
		FireRateMachineTower = .40f;

		// If you also have fighter stats, reset those too
		BulDmgAutoFighter = 20f;
		BulDmgLaserFighter = 10f;
		BulDmgMachineFighter = 2.5f;

		FireRateAutoFighter = .70f;
		FireRateLaserFighter = .50f;
		FireRateMachineFighter = .40f;

		GD.Print("Upgrades reset to default");
	}


}
