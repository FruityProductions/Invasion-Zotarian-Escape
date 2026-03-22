using Godot;
using System;

public partial class MachineGunBulletTower : Bullet
{
	public override float _attackDamage {get; protected set;} = Global.Instance.BulDmgMachineTower;
	//public Attack attack;

	public override void _Ready()
	{
		AddToGroup("PlayerBullets");

		// attack = new Attack()
		// {
		// 	AttackDamage = _attackDamage,
		// 	AttackPosition = GlobalPosition
		// };
	}
	
	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnVisibleOnScreenNotifier2DScreenExited()
	{
		QueueFree();
	}
}
