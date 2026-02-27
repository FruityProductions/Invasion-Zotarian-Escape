using Godot;
using System;

public partial class Main : Node
{
	private int _XP;
	public override void _Ready()
	{
		var tower = GetNode<TowerShip1>("TowerShip1");
		tower.GameOver += GameOver;
	}


	//public void GameOver()
	//{
		//var menuMusic = GetNode<AudioStreamPlayer>("MenuMusic");
		//menuMusic.Play();
//
		//var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");
		//fightMusic.Stop();
//
		//GetNode<BasicUi>("BasicUI").ShowGameOver();
//
		//Fighter fighter = GetNode<Fighter>("Fighter");
		//fighter.SpawnExplosion();
		//fighter.Hide();
		//fighter.Started = false;
		//var ui = GetNode<BasicUi>("/root/main/BasicUI");
		//ui.EmitSignal(nameof(BasicUi.ReturnToMenu));
		//GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);
	//}
	/* Player dies
	Gameover UI is displayed
	player presses a button
	UI tells game controller to reset*/
	public void GameOver()
	{
		// Music swap
		var menuMusic = GetNode<AudioStreamPlayer>("MenuMusic");
		var fightMusic = GetNode<AudioStreamPlayer2D>("FightMusic");

		if (fightMusic.Playing) fightMusic.Stop();
		if (!menuMusic.Playing) menuMusic.Play();

		// Show Game Over overlay
		var ui = GetNode<BasicUi>("BasicUI");
		ui.ShowGameOver();

		// Stop gameplay visuals
		Fighter fighter = GetNode<Fighter>("Fighter");
		fighter.SpawnExplosion();
		fighter.Hide();
		fighter.Started = false;

		GetTree().CallGroup("Enemies", Node.MethodName.QueueFree);
	}

	
	public void NewGame()
	{
		//var menuMusic = GetNode<AudioStreamPlayer>("MenuMusic");
		//menuMusic.Stop();
		GD.Print("NewGame() called");
		// Reset XP
		_XP = 0;
		
		TowerShip1 tower = GetNode<TowerShip1>("TowerShip1");
		tower.currentHealth = tower.MaxHealth;
	}
}
