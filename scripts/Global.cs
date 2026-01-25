using Godot;
using System;

[GlobalClass]
public partial class Global : Node
{
	public static Global Instance {get; private set;}
	[Export]
	public int XPCurrent {get; set;}
	[Export]
	public int XPTotal {get; set;}
	public float XPMaxForLevelUp {get; set;} = 100f;

	/********************************************* Bullet Damages *********************************************************/

	// Bullet damage for the auto cannon bullets. BulDmg shorthand
	[Export] public float BulDmgAuto {get; set;} = 10f;

	// Laser damage for laser (called bullet for consistant naming convention)
	[Export] public float BulDmgLaserBeam {get; set;} = 5f;

	[Export] public float LaserDamageFighter {get; set;} = 5f;
	// Bullet damage for the machine gun
	[Export] public float BulDmgMachineGun {get; set;} = 5f;


	/**************************************************** Fire Rates *****************************************************/
	[Export] public float FireRateAuto {get; set;}

	[Export] public float FireRateLaser {get; set;}
	
	[Export] public float FireRateFighterLaser {get; set;} = 0.5f;

	[Export] public float FireRateMachine {get; set;}


	/******************************************* Enemy Health ************************************************************/
	[Export]
	public float SpiderHealth {get; set;} = 25f;
	[Export]
	public float AsteroidHealth {get; set;} = 40f;
	public float SmallAsteroidHealth {get; set;} = 5f;


	/***************************** Constructor allowing for use throughout game ****************************************/
	public override void _Ready()
	{
		Instance = this;
	}
	// ************************************Laser Variables **************************************************************/
	[Export] public float LaserDurationFighter {get; set;} = 0.15f;
	[Export] public float FighterLaserPitch {get; set;} = 2.0f;
}
