using Godot;
using System;

public partial class Enemy : Area2D
{
	[Export]
	public virtual float _health {get; protected set;}
	
	private bool _isDead = false;

	public void TakeDamage(float damage)
	{
		if(_isDead) return;
		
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
