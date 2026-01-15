using Godot;
using System;

public partial class Enemy : Area2D
{
	[Export]
	public float Health  {get; set;} = 5f;
	
	private bool _isDead = false;

	public void TakeDamage(float damage)
	{
		if(_isDead) return;
		
		Health -= damage;
		if (Health <= 0f)
		{
			_isDead = true;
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
