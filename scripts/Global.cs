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
	[Export] public float BulDmgAutoTower {get; set;} = 10f; //
	[Export] public float BulDmgAutoFighter {get; set;} = 10f; //

	// Laser damage for laser (called bullet for consistant naming convention)
	[Export] public float BulDmgLaserFighter {get; set;} = 5f; //
	[Export] public float BulDmgLaserTower {get; set;} = 5f; //

	// Bullet damage for the machine gun
	[Export] public float BulDmgMachineTower {get; set;} = 5f; //
	[Export] public float BulDmgMachineFighter {get; set;} = 5f; //


	// Damage override works, but firerate override doesn't seem to work for lasers

	/**************************************************** Fire Rates *****************************************************/
	[Export] public float FireRateAutoTower {get; set;} = 0.25f; //
	[Export] public float FireRateAutoFighter {get; set;} = 0.3f; //
	[Export] public float FireRateLaserTower {get; set;} = 1f; //
	[Export] public float FireRateLaserFighter {get; set;} = 0.5f; //
	[Export] public float FireRateMachineTower {get; set;} = 0.2f; //
	[Export] public float FireRateMachineFighter {get; set;} = 0.2f; //

	// ************************************Laser Variables **************************************************************/
	[Export] public float LaserDurationFighter {get; set;} = 0.15f;
	[Export] public float LaserPitchFighter {get; set;} = 2.0f;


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
}
