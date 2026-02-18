using Godot;
using System;

public partial class SkeletonMon : Area2D
{
	[Export] public Texture2D BoneTexture;
	[Export] public int BoneCount = 8;
	[Export] public float BoneSpacing = 12f;
	[Export] public float GrowDelay = 0.15f; // seconds

	private Node2D bonesNode;
	private int currentBone = 0;
	private Timer growTimer;

	public override void _Ready()
	{
		bonesNode = GetNode<Node2D>("Bones");

		// Create the Timer
		growTimer = new Timer();
		growTimer.WaitTime = GrowDelay;
		growTimer.OneShot = false; // repeat until all bones added
		growTimer.Autostart = true;
		AddChild(growTimer);

		growTimer.Timeout += OnGrowTimerTimeout;
	}

	private void OnGrowTimerTimeout()
	{
		if (currentBone >= BoneCount)
		{
			growTimer.Stop(); // stop when all bones are added
			return;
		}

		Sprite2D bone = new Sprite2D();
		bone.Texture = BoneTexture;
		bone.Position = new Vector2(0, -currentBone * BoneSpacing);
		bonesNode.AddChild(bone);

		currentBone++;
	}
}
