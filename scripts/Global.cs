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
	public int XPMaxForLevelUp {get; set;} = 100;

	// Bullet damage for the auto cannon bullets. BulDmg shorthand
	[Export]
	public float BulDmgAuto {get; set;} = 10;

	// Laser damage for laser (called bullet for consistant naming convention)
	[Export]
	public float BulDmgLaserBeam {get; set;} = 5;
	[Export]
	// Bullet damage for the machine gun
	public float BulDmgMachineGun {get; set;} = 15;
	[Export]
	public float SpiderHealth {get; set;} = 25;
	[Export]
	public float AsteroidHealth {get; set;} = 40;

	[Export]
	public float FireRateAuto {get; set;}
	[Export]
	public float FireRateLaser {get; set;}
	[Export]
	public float FireRateMachine {get; set;}

	public override void _Ready()
	{
		Instance = this;
	}
}
