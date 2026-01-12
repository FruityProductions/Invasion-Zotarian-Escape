using Godot;
using System;

public partial class AutoCannonBullet : Bullet
{
	[Export]
	public float AttackDamage {get; set;} = 10;

	public override void _Ready()
	{
		AddToGroup("PlayerBullets");
	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}

	private void OnHitboxBodyEntered(Hitbox body)
	{
		if (body.HasMethod("Damage"))
		{
			
			Attack attack = new Attack();
			attack.AttackDamage = AttackDamage;
			attack.AttackPosition = GlobalPosition;
			body.Damage(attack);
		}
	}
}
