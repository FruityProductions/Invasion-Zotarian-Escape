using Godot;
using System;

public partial class LevelBoss : Node
{
	public PackedScene BossScene;

	private BossDrednaught _boss;

	private AudioStreamPlayer2D _bossMusic;

	public override async void _Ready()
	{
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
}
