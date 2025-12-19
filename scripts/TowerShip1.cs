using Godot;
using System;

public partial class TowerShip1 : StaticBody2D
{
	[Export] 
	public int MaxHealth = 500; 
	
	[Export] 
	public int SpiderDamage { get; set; } = 15;

	[Export] 
	public PackedScene ExplosionScene;
	
		// Turret node, exported to be selectable in the client
	[Export] 
	public Node2D Turret {get; private set;}
	
	[Export]
	public PackedScene ProjectileScene {get; private set;}
	
	//Launch power for bullets
	[Export]
	public float LaunchPower {get;  set;} = 9999;
	
	//Group name for projectiles parent
	[Export]
	public StringName ProjectilesParentGroup {get; private set;} = "ProjectilesParent";
	
	[Export]
	public float DetectionRange {get; set;} = 1000f;

	[Signal] 
	public delegate void GameOverTriggerEventHandler();
	
	[Signal]
	public delegate void TowerDestroyedEventHandler();
	
	public int currentHealth;
	
	/********************************************** private global variables *****************************************************************/
	//reference to UI bar
	private ProgressBar healthBar; 
	private Vector2 _aimDirection;
	private Node _projectilesParent;
	private Area2D _closestEnemy;
	private Timer FireRateTimer;

	public override void _Ready()
	{
		// Hide tower ship until NewGame is pressed.
		Hide();
		currentHealth = MaxHealth;
		//Get the ProgressBar
		//The Bar is a child of this node. If Bar is moved, update the path to the correct node
		//Ex. If moved to the UI layer use: healthBar = GetNode<ProgressBar>("/root/Main/UI/health_bar");
		healthBar = GetNode<ProgressBar>("health_bar");
		
		UpdateHealthBar();
		
		_projectilesParent = GetTree().GetFirstNodeInGroup(ProjectilesParentGroup);

		FireRateTimer = GetNode<Timer>("FireRateTimer");



		// Removing this so a permanent fire timer can exist in the inspector
		//Create and set up fire timer
		//_fireTimer = new Timer();
		//_fireTimer.WaitTime = FireRate;

		//_fireTimer.AutoStart = false;
		//_fireTimer.OneShot = false; //Repeating = true
		//AddChild(_fireTimer);
		
		//Connect timer to fire method
		//Every time timeout happens we fire a bullet
		//_fireTimer.Timeout += OnFireTimerTimeout;
	}
	public override void _Process(double delta)
	{

		/*********************************************** Turret Aiming ***********************************************/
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
			Turret.Rotation = GlobalPosition.AngleTo(closestEnemy.GlobalPosition);
			
			//Calculate aim direction for bullets
			_aimDirection = GlobalPosition.DirectionTo(closestEnemy.GlobalPosition);
		}
	}

	/********************************************** Turret Firing *******************************************/
	public void StartFiring()
	{
		FireRateTimer.Start();
		GD.Print("Tower started Firing");
	}
	public void StopFiring()
	{
		FireRateTimer.Stop();
		GD.Print("Tower stopped firing");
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
			GD.Print("Tower hit: Current health: " + currentHealth);
		}
	}

	private void OnFireRateTimerTimeout()
	{
		ShootBullet();
	}
	private void ShootBullet(){
		//instantiate bullet
		Bullet projectileInstance = ProjectileScene.Instantiate<Bullet>();
		
		//Add to projectiles parent
		_projectilesParent.AddChild(projectileInstance);
		
		//Need offset so bullet doesn't push tower, just like with fighter or any object with collision 
		float spawnOffset = 50f;
		projectileInstance.GlobalPosition = GlobalPosition + (_aimDirection * spawnOffset);

		//Apply force to the bullet
		Vector2 launchVector = _aimDirection * LaunchPower;
		projectileInstance.ApplyForce(launchVector);
		
		
	}
private void UpdateHealthBar()
{
	if(healthBar != null)
	{
		healthBar.MaxValue = MaxHealth;
		healthBar.Value = currentHealth;
		GD.Print($"Health Bar Updated - Max: {MaxHealth}, Current: {currentHealth}, Bar Value: {healthBar.Value}");
	}
	else
	{
		GD.PrintErr("ERROR: healthBar is NULL!");
	}
}

	private void Die()
	{
		GD.Print("Tower destroyed!");
		// Signals to other scrips that the Game Over function should be called
		EmitSignal(SignalName.GameOverTrigger);
		SpawnExplosion();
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

	}
}
