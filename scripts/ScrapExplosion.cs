using Godot;
using System;

public partial class ScrapExplosion : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		CpuParticles2D metals = GetNode<CpuParticles2D>("Metals");
		CpuParticles2D sheets = GetNode<CpuParticles2D>("Sheets");
		CpuParticles2D cogs = GetNode<CpuParticles2D>("Cogs");
		CpuParticles2D rods = GetNode<CpuParticles2D>("Rods");
		CpuParticles2D pieces = GetNode<CpuParticles2D>("Pieces");

		metals.Emitting = true;
		sheets.Emitting = true;
		cogs.Emitting = true;
		rods.Emitting = true;
		pieces.Emitting = true;

	}

}
