using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class Global : Node
{
	//Listens for a method named XPChanged. Delegate ends with EventHandler and creates a signal named XPChanged
	//Any event that uses XPChanged must look like this
	//BasicUI calls OnXPChanged
	[Signal]
	public delegate void XPChangedEventHandler(float current, float max);
	public static Global Instance {get; private set;}
	
	/*************************** XP variables ********************************************/
	public float XPCurrent = 0; 
	public float XPMaxForLevelUp = 100;
	public float XPLevel = 0;


	[Export]
	public int XPTotal {get; set;}
	/****************************** Upgrade slots to keep persistant *******************/
	
	public List<Upgrade> Upgrades;
	public bool ShockwaveUpgrade = false;

	/*********************** Dash Variables ************************************/
	[Export] public float DashDamage {get; set;} = 10f;
	[Export] public float DashCooldown {get; set;} = 0.5f;
	[Export] public float DashDistanceTime {get; set;} = 0.25f;
	[Export] public bool DashExtra {get; set;} = false;



	/*********************** AutoCannon Tower Variables ******************************/

	// Bullet damage for the auto cannon bullets. BulDmg shorthand
	[Export] public float BulDmgAutoTower {get; set;} = 20f;

	// Fire Rates
	[Export] public float FireRateAutoTower {get; set;} = 0.7f;
	[Export] public bool AutoTowerBulletExplosion {get; set;} = false;
	[Export] public bool AutoTowerBulletExplosionRadiusIncrease {get; set;} = false;
	[Export] public bool AutoTowerBurstFire {get; set;} = false;

	/*********************** AutoCannon Fighter Variables ******************************/

	[Export] public float BulDmgAutoFighter {get; set;} = 20f;
	[Export] public float FireRateAutoFighter {get; set;} = 0.7f;
	[Export] public bool AutoFighterBulletExplosion {get; set;} = false;
	[Export] public bool AutoFighterBulletExplosionRadiusIncrease {get; set;} = false;
	[Export] public bool AutoFighterBurstFire {get; set;} = false;



	/*********************** Laser Fighter Variables ***********************************/

	// Laser damage for laser (called bullet for consistant naming convention)
	[Export] public float BulDmgLaserFighter {get; set;} = 10f;

	// Fire Rates
	[Export] public float FireRateLaserFighter {get; set;} = 0.7f;
	// Extra Vars
	[Export] public float LaserDurationFighter {get; set;} = 0.15f;
	[Export] public float LaserPitchFighter {get; set;} = 2.0f;

	[Export] public bool LaserFighterSizeUp1 {get; set;} = false;
	[Export] public bool LaserFighterSizeUp2 {get; set;} = false;

	/*********************** Laser Tower Variables ***********************************/

	[Export] public float BulDmgLaserTower {get; set;} = 10f;
	[Export] public float FireRateLaserTower {get; set;} = 0.7f;
	[Export] public bool LaserTowerSizeUp1 {get; set;} = false;
	[Export] public bool LaserTowerSizeUp2 {get; set;} = false;



	/*********************** Machine Gun Fighter Variables ******************************/

	// Bullet damage for the machine gun
	[Export] public float BulDmgMachineFighter {get; set;} = 2.5f;
	[Export] public float FireRateMachineFighter {get; set;} = 0.2f;
	// Extra Vars
	[Export] public bool MachineFighterUpgrade = false;
	[Export] public bool MachineFighterBulletExplosion = false;
	[Export] public bool MachineFighterBulletExplosionRadiusIncrease = false;

	/*********************** Machine Gun Tower Variables ******************************/
	[Export] public float BulDmgMachineTower {get; set;} = 2.5f;
	[Export] public float FireRateMachineTower {get; set;} = 0.2f;
	// Double fire upgrade
	[Export] public bool MachineTowerUpgrade = false;

	// Explosive upgrade booleans
	[Export] public bool MachineTowerBulletExplosion = false;
	[Export] public bool MachineTowerBulletExplosionRadiusIncrease = false;


	/******************************************* Enemy Health ************************************************************/
	[Export]
	public float SpiderHealth {get; set;} = 20f;
	[Export]
	public float AsteroidHealth {get; set;} = 20f;
	public float SmallAsteroidHealth {get; set;} = 5f;
	[Export]
	public float SpaceshipEnemyHealth {get; set; } = 25f;
	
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
		Upgrades = new List<Upgrade>();
	}
	
	/* ******************************** AddXP method so scrap from any enemy can be collected *******************************************/
	public void AddXP(float amount)
	{
		//GD.Print("XP added, XPChanged emitted");

		XPCurrent += amount;
		//Mathf.Min prevents the current value from exceeding the max value
		// XPCurrent = Mathf.Min(XPCurrent, XPMaxForLevelUp); - I am pretty sure this line was preventing levelups to happen -Laura
		//XPChanged is signal at top of this class/OnXPChanged is in BasicUI is called. XPCurrent will be increased in BasicUI
		EmitSignal(nameof(XPChanged), XPCurrent, XPMaxForLevelUp);
	}
	//This needs to be async because the basicui is not it's own level. It needs to wait for the level to clear first. 
	
	public void ResetUpgrades()
	{
		// Here we just reset all variables to equal the base value set here in global
	}

}
