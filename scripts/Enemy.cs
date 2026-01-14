using Godot;
using System;

public partial class Enemy : Area2D
{
    [Export]
    public float Health {get; set;}

    public void TakeDamage(float damage)
	{
		if (Health > 0)
		{
			//Take damage equal to the attack's attack damage
			Health -= damage;

            // Check to see if health is 0, if so Call the child class' die function
			if (Health <= 0) Die();
		}
	}

    public virtual void Die()
    {
        // print statement for debugging purposes
        GD.Print("Parent Method Hit");
        // Create a new version of these in each enemy
    }
}