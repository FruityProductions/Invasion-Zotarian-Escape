using Godot;
using System;

public partial class Main : Node
{
	private int _XP;
	[Export] public PackedScene pauseMenu {get; set;}
	public override void _Ready()
	{

		var menuMusic = GetNode<AudioStreamPlayer>("MenuMusic");

		var tower = GetNode<TowerShip1>("TowerShip1");
		tower.GameOver += GameOver;
	}

	public override void _Input(InputEvent @event)
	{
		
		if (@event.IsActionPressed("Pause"))
		{
			if (GetNodeOrNull<PauseMenu>("PauseMenu") == null)
			{
				PauseMenu instance = pauseMenu.Instantiate<PauseMenu>();
				AddChild(instance);				
			}

		}
	}

	public void GameOver()
	{
		var menuMusic = GetNode<AudioStreamPlayer>("MenuMusic");
		menuMusic.Play();

		var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");
		fightMusic.Stop();

		GetNode<BasicUi>("BasicUI").ShowGameOver();

		Fighter fighter = GetNode<Fighter>("Fighter");
		fighter.SpawnExplosion();
		fighter.Hide();
		fighter.Started = false;

		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);
	}
	
	public void NewGame()
	{
		var menuMusic = GetNode<AudioStreamPlayer>("MenuMusic");
		//menuMusic.Stop();
		GD.Print("NewGame() called");
		// Reset XP
		_XP = 0;
		
		TowerShip1 tower = GetNode<TowerShip1>("TowerShip1");
		tower.currentHealth = tower.MaxHealth;
	}
}
