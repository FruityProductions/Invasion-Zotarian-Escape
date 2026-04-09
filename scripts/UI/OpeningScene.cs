using Godot;
using System;

public partial class OpeningScene : Node
{
	private VideoStreamPlayer _video;

	public override void _Ready()
	{
		_video = GetNode<VideoStreamPlayer>("VideoStreamPlayer");
		_video.Finished += OnVideoFinished;
		_video.Play();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("Dash"))
		{
			OnVideoFinished();
		}
	}

	private void OnVideoFinished()
	{
		GetTree().ChangeSceneToFile("res://scenes/main.tscn");
	}
}
