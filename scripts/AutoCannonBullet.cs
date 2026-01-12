using Godot;
using System;

public partial class AutoCannonBullet : Bullet
{
	public override void _Ready()
	{
		AddToGroup("PlayerBullets");
	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}
}
