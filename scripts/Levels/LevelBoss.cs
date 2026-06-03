using Godot;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;


public partial class LevelBoss : Node
{
	public PackedScene BossScene;
	public PackedScene MiniBossDrednaught;
	public List<MiniBossDrednaught> _miniBosses = new List<MiniBossDrednaught>();
	
	private BossDrednaught _boss;

	private AudioStreamPlayer2D _phase1Intro;
	private AudioStreamPlayer2D _phase1Loop;
	private AudioStreamPlayer2D _phase1WindDown;
	private AudioStreamPlayer2D _phase2Loop;
	private AudioStreamPlayer2D _phase2WindDown;
	private int _miniBossesAlive = 0;

	public override async void _Ready()
	{

		var menuMusic = GetNodeOrNull<AudioStreamPlayer>("/root/main/MenuMusic");
		var fightMusic = GetNodeOrNull<AudioStreamPlayer2D>("/root/main/FightMusic");

		menuMusic?.Stop();
		fightMusic?.Stop();
		//Set up nodes to play boss music 
		_phase1Intro = GetNode<AudioStreamPlayer2D>("Phase1Intro");
		_phase1Loop = GetNode<AudioStreamPlayer2D>("Phase1Loop");
		_phase1WindDown = GetNode<AudioStreamPlayer2D>("Phase1WindDown");
		_phase2Loop = GetNode<AudioStreamPlayer2D>("Phase2Loop");
		_phase2WindDown = GetNode<AudioStreamPlayer2D>("Phase2WindDown");
		_phase1Intro.AddToGroup("BossMusic");
		_phase1Loop.AddToGroup("BossMusic");
		_phase1WindDown.AddToGroup("BossMusic");
		_phase2Loop.AddToGroup("BossMusic");
		_phase2WindDown.AddToGroup("BossMusic");
		//Switch to loop when into is finished
		_phase1Intro.Finished += OnPhase1IntroFinished;
		_phase1Intro.Play();
		//spawn fighter and tower. 
		var fighter = GetNode<Fighter>("/root/main/Fighter");
		var startPosition = GetNode<Marker2D>("StartPosition");
		fighter.Start(startPosition.Position);
		TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
		tower.Show();

		GetTree().CreateTimer(0.1).Timeout += () =>
		{		//Make Towership start firing
			if (tower.Weapon != null && tower.Weapon.HasMethod("StartFiring"))
				tower.Weapon.Call("StartFiring");
		};
		
		tower.currentHealth = 500;
		tower.MaxHealth = 500;
		BossScene = GD.Load<PackedScene>("res://scenes/Characters/Enemies/BossDrednaught.tscn");
		MiniBossDrednaught = GD.Load<PackedScene>("res://scenes/Characters/Enemies/MiniBossDrednaught.tscn");
		
		// Small delay before boss appears
		await ToSignal(GetTree().CreateTimer(2.0f), "timeout");

		_boss = BossScene.Instantiate<BossDrednaught>();
		_boss.GlobalPosition = new Vector2(400, -200);

		AddChild(_boss);

	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	private void OnPhase1IntroFinished()
	{
		_phase1Loop.Play();
	}
	
	public async void EnterPhase2()
	{
		GD.Print("_______________________ENTER PHASE 2 BOSS FIGHT CALLED__________________________________");
		_phase1Intro.Stop();
		_phase1Loop.Stop();

		if (!_phase1WindDown.Playing)
			_phase1WindDown.Play();

		_phase2Loop.Play();

		Vector2[] spawnCorners = new Vector2[]
		{
			new Vector2(-150, -150),   // top left offscreen
			new Vector2(1430, -150),   // top right offscreen
			new Vector2(1430, 870),    // bottom right offscreen
			new Vector2(-150, 870)     // bottom left offscreen
		};

		//Get corners to put the bosses in
		Vector2[] corners = new Vector2[]
		{
			new Vector2(120, 120),    // top left
			new Vector2(1160, 120),   // top right
			new Vector2(1160, 600),   // bottom right
			new Vector2(120, 600)     // bottom left
		};
		//5 second timer to let cooldown track play
		await ToSignal(GetTree().CreateTimer(5.0f), "timeout");
		for (int i = 0; i < corners.Length; i++)
		{
			var miniBoss = MiniBossDrednaught.Instantiate<MiniBossDrednaught>();

			// start offscreen
			miniBoss.GlobalPosition = spawnCorners[i];

			// tell it which visible corner to fly toward
			miniBoss.TargetCorner = corners[i];

			GetParent().AddChild(miniBoss);
			_miniBosses.Add(miniBoss);
		}
		_miniBossesAlive = _miniBosses.Count;
		//Wait two seconds to let enemies get into the corner from offscreen
		await ToSignal(GetTree().CreateTimer(2.0f), SceneTreeTimer.SignalName.Timeout);
		//Start the phase 2 shoot timer so mini bosses shoot together
		//_phase2ShootTimer.Start();
		
	}

	public async Task EnterPhase3()
	{
		_phase2Loop.Stop();

		if (!_phase2WindDown.Playing)
			_phase2WindDown.Play();

		await ToSignal(GetTree().CreateTimer(5f), "timeout");
	}
	public void StopAllBossMusic()
	{
		_phase1Intro?.Stop();
		_phase1Loop?.Stop();
		_phase1WindDown?.Stop();
		_phase2Loop?.Stop();
		_phase2WindDown?.Stop();
	}
	
}
