using Godot;
using System;

public partial class Scrap : Area2D
{
	public int XpValue = 5;
	
	public override void _Ready()
	{
		//set an eventlistener for body entered
		BodyEntered += OnBodyEntered;
	}
	public void OnBodyEntered(Node body)
	{
		//if fighter enters body of scrap call AddXP from Global.cs and clear from map. 
		if(body is Fighter)
		{
			//AddXP method in Global.cs is called and passes in XPValue to be increased.
			Global.Instance.AddXP(XpValue);
			QueueFree();
		}        
		QueueFree();
	}
}
