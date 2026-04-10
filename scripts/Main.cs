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

	/* Player dies
	Gameover UI is displayed
	player presses a button
	UI tells game controller to reset*/
	public void GameOver()
	{
		GD.Print("GameOver() called");

		var menuMusic = GetNodeOrNull<AudioStreamPlayer>("MenuMusic");
		var fightMusic = GetNodeOrNull<AudioStreamPlayer2D>("FightMusic");

		fightMusic?.Stop();
		GetTree().CallGroup("BossMusic", "stop");
		var levelRoot = GetNodeOrNull<Node>("/root/main/GameController/LevelRoot");

		if (levelRoot == null)
		{
			GD.Print("levelRoot is NULL");
		}
		else
		{
			GD.Print("levelRoot found: " + levelRoot.Name);
			GD.Print("Child count: " + levelRoot.GetChildCount());

			for (int i = 0; i < levelRoot.GetChildCount(); i++)
			{
				var child = levelRoot.GetChild(i);
				GD.Print("Child " + i + ": " + child.Name + " type: " + child.GetType().Name);
			}
		}

		var currentLevel = levelRoot?.GetChildCount() > 0 ? levelRoot.GetChild(0) : null;

		if (currentLevel == null)
		{
			GD.Print("currentLevel is NULL");
		}
		else
		{
			GD.Print("currentLevel found: " + currentLevel.Name);
			GD.Print("currentLevel type: " + currentLevel.GetType().Name);
		}

		if (currentLevel is LevelBoss bossLevel)
		{
			GD.Print("LevelBoss found, stopping boss music");
			bossLevel.StopAllBossMusic();
		}
		else
		{
			GD.Print("currentLevel is NOT LevelBoss");
		}

		if (menuMusic != null && !menuMusic.Playing)
			menuMusic.Play();

		var ui = GetNode<BasicUi>("BasicUI");
		ui.ShowGameOver();

		var fighter = GetNodeOrNull<Fighter>("Fighter");
		if (fighter != null)
		{
			fighter.SpawnExplosion();
			fighter.Hide();
			fighter.Started = false;
		}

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
