using Godot;
using System;

public partial class TowerShip1 : StaticBody2D
{ 
	public float MaxHealth = 500; 
	public int SpiderDamage = 15;
	public PackedScene ExplosionScene;
	public Node2D Weapon;
	private Node2D _turretSpawnPoint1;
	private Node2D _turretSpawnPoint2;
	private Node2D _turretSpawnPoint3;
	public float currentHealth;
	private bool _isDead = false;
	private int turretCount = 0;
	
	[Signal] 
	public delegate void GameOverEventHandler();
	
	/********************************************** private global variables *****************************************************************/
	//reference to UI bar
	private ProgressBar healthBar; 
	private Vector2 _aimDirection;

	public override void _Ready()
	{
		ExplosionScene = GD.Load<PackedScene>("res://scenes/Effects/TowershipExplosion.tscn");
		//Instantiate weapon node
		//Weapon = WeaponScene.Instantiate<Node2D>();
		//AddChild(Weapon);

		// Hide tower ship until NewGame is pressed.
		Hide();
		currentHealth = MaxHealth;
		//The Bar is a child of this node. If Bar is moved, update the path to the correct node
		healthBar = GetNode<ProgressBar>("health_bar");
		
		UpdateHealthBar();
	}
	/******************************************************Process*******************************************************************************************/
	public override void _Process(double delta)
	{
		//return until weapon is not null
	 	if (Weapon == null)
		return;
		// Getting the enemy node tree
		var enemies = GetTree().GetNodesInGroup("Enemies");
		
		//Variables to track the closest enemy
		Area2D closestEnemy = null;
		float shortestDistance = 10000000000;
		
		//Loop through enemies on screen
		foreach(Node enemy in enemies)
		{
			if(enemy is Area2D enemyArea)
			{
				//Subtract tower position from enemy position to get distance vector
				Vector2 distanceVector = enemyArea.GlobalPosition - GlobalPosition;
				float distance = distanceVector.Length();
			
				//If the next enemy is closer, update shortest distance
				if(distance < shortestDistance)
				{
					shortestDistance = distance;
					closestEnemy = enemyArea;
				}
			}
		}
		if(closestEnemy != null)
		{
			//set vector to point at nearest enemy
			Weapon.Rotation = GlobalPosition.AngleTo(closestEnemy.GlobalPosition);
			
			//Calculate aim direction for bullets
			_aimDirection = GlobalPosition.DirectionTo(closestEnemy.GlobalPosition);
			
			if(Weapon.HasMethod("SetAimDirection"))
			{
				//Call SetAimDirection From weapon class and pass in parameter _aimDirection
			Weapon.Call("SetAimDirection", _aimDirection);
			}
		}
	}

	public void EquipWeapon(PackedScene weaponScene)
	{
		if (weaponScene == null)
		{
			GD.PrintErr("EquipWeapon called with null scene.");
			return;
		}



		// Keeping track of number of turrets
		turretCount += 1;

		// Add new weapon
		Weapon = weaponScene.Instantiate<Node2D>();

		if (turretCount == 1)
		{
			_turretSpawnPoint1 = GetNode<Marker2D>("TurretSpawnPoint1");
			_turretSpawnPoint1.AddChild(Weapon);
		}
		else if (turretCount == 2)
		{
			_turretSpawnPoint2 = GetNode<Marker2D>("TurretSpawnPoint2");
			_turretSpawnPoint2.AddChild(Weapon);
		}
		else if (turretCount == 3)
		{
			_turretSpawnPoint3 = GetNode<Marker2D>("TurretSpawnPoint3");
			_turretSpawnPoint3.AddChild(Weapon);
		}
		else
		{
			GD.PrintErr("ERROR, COULD NOT EQUIP TOWER WEAPON");
		}
	}

	public void TakeDamage(int amount)
	{
		currentHealth -= amount;
		if (currentHealth <= 0)
		{
			currentHealth = 0;
			UpdateHealthBar();
			Die();
		}
		else
		{
			UpdateHealthBar();
			//GD.Print("Tower hit: Current health: " + currentHealth);
		}
	}

private void UpdateHealthBar()
{
	if(healthBar != null)
	{
		healthBar.MaxValue = MaxHealth;
		healthBar.Value = currentHealth;
		//GD.Print($"Health Bar Updated - Max: {MaxHealth}, Current: {currentHealth}, Bar Value: {healthBar.Value}");
	}
	else
	{
		GD.PrintErr("ERROR: healthBar is NULL!");
	}
}

	private void Die()
	{
		if (_isDead) return; 
		_isDead = true;

		GD.Print("Tower destroyed!");

		EmitSignal(SignalName.GameOver);
		CallDeferred("SpawnExplosion");
		Hide(); 
	}

	private void SpawnExplosion()
	{

		if (ExplosionScene == null)
		{
			GD.PrintErr("ERROR: ExplosionScene is not assigned in the inspector!");
			return;
		}

			Node2D explosion = ExplosionScene.Instantiate<Node2D>();
			
			explosion.GlobalPosition = GlobalPosition;
			
			GetTree().Root.AddChild(explosion);

			//explosion frees itself 
			//await ToSignal(GetTree().CreateTimer(5), Timer.SignalName.Timeout);
			//explosion.QueueFree();

	}
}
