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

	[Export]
	public float BulletDamageAutoCannon {get; set;} = 5;

	public override void _Ready()
	{
		Instance = this;
	}
}
