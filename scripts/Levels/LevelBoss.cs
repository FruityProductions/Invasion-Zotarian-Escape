using Godot;
using System;
using System.Threading.Tasks;

public partial class LevelBoss : Node
{
	public PackedScene BossScene;

	private BossDrednaught _boss;

	private AudioStreamPlayer2D _phase1Intro;
	private AudioStreamPlayer2D _phase1Loop;
	private AudioStreamPlayer2D _phase1WindDown;
	private AudioStreamPlayer2D _phase2Loop;
	private AudioStreamPlayer2D _phase2WindDown;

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

		await ToSignal(GetTree().CreateTimer(5.0f), "timeout");

		_phase2Loop.Play();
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
