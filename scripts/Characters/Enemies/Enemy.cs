using Godot;
using System;

public partial class Enemy : Area2D
{
	[Export]
	public virtual float _health {get; protected set;}
	public bool ImmuneToTowerDamage { get; set; } = false;//Only used for tutorial level so the player can learn how to collect scrap
	
	private bool _isDead = false;

	public virtual void TakeDamage(float damage)
	{
		if(_isDead) return;
		
		if (this is BossDrednaught boss)
		{
			boss.UpdateHealthBar();
		}
		if (this is MiniBossDrednaught miniBoss)
		{
			miniBoss.UpdateHealthBar();
		}
		_health -= damage;
		if (_health <= 0f)
		{
			_isDead = true; // Prevents multiole death triggers
			CallDeferred(nameof(Die));
		}
	}

	public virtual void Die()
	{
		// print statement for debugging purposes
		GD.Print("Parent Method Hit! Die() called. Not overwritten");
		// Create a new version of these in each enemy
	} 
}
