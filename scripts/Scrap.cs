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
			Global.Instance.AddXP(XpValue);
			QueueFree();
		}        
		QueueFree();
	}
}
