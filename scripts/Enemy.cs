using Godot;
using System;

public partial class Enemy : Area2D
{
	public virtual float Health  {get; set;} // Should be set in each child-class. This helps maintain global's importance
	
	private bool _isDead = false;

	public void TakeDamage(float damage)
	{
		if(_isDead) return;
		
		Health -= damage;
		if (Health <= 0f)
		{
			_isDead = true; // Do we need the _isDead variable? If we are calling the Die method, then that should take care of it, just curious - Laura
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
