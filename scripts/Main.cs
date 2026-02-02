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

	public void GameOver()
	{
		var menuMusic = GetNode<AudioStreamPlayer2D>("MenuMusic");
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
		var menuMusic = GetNode<AudioStreamPlayer2D>("MenuMusic");
		menuMusic.Stop();
		GD.Print("NewGame() called");
		// Reset XP
		_XP = 0;
		
		TowerShip1 tower = GetNode<TowerShip1>("TowerShip1");
		tower.currentHealth = tower.MaxHealth;
//BasicUI calls startGame. This method was being called twice. 
		//// Start Level 1 through GameController
		//var gameController = GetNode<GameController>("GameController");
		//gameController.StartGame();
	}

	// ////////////////////////////////////// MUSIC LOOP FUNCTIONS /////////////////////////////////////////////////////
	
	private void OnMenuMusicFinished()
	{
		var music = GetNode<AudioStreamPlayer2D>("MenuMusic");
		music.Play();
	}
	
	private void OnFightMusicFinished()
	{
		var music = GetNode<AudioStreamPlayer2D>("FightMusic");
		music.Play();
	}

	//private void OnAddXP()
	//{
		//_XP += 1;
	//}
}
