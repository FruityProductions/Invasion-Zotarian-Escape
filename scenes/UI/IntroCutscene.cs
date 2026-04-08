using Godot;
using System;

public partial class IntroCutscene : Control
{
	[Signal]
	public delegate void CutsceneFinishedEventHandler();
	private TextureRect _background;
	private RichTextLabel _messageLabel;
	private Timer _timer;

	private string[] _images =
	{
		"res://assets/Cutscene/orbital_ring.webp",
		"res://assets/Cutscene/MoonExplode.jpg",
		"res://assets/Cutscene/spaceFleet.jpg",
	};

	private string[] _texts =
	{
		"A long time ago in a galaxy far far away...",
		"The Zotarian fleet approaches Earth.",
		"Only one towership remains online.",
	};

	private int _currentSlide = 0;

	private double _textSpeed = 30f;
	private double _typeTimer;
	private string _fullText = "";

	public override void _Ready()
	{
		_background = GetNode<TextureRect>("TextureRect");
		_messageLabel = GetNode<RichTextLabel>("RichTextLabel");
		_timer = GetNode<Timer>("Timer");

		_timer.Timeout += NextSlide;

		ShowSlide();
		_timer.Start();
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("Dash"))
		{
			//Finish the text display. Press again to skip to next image and text block
			if (_messageLabel.VisibleCharacters < _fullText.Length)
			{
				// Finish typing instantly
				_messageLabel.VisibleCharacters = _fullText.Length;
				_typeTimer = _fullText.Length;
			}
			else
			{
				// Skip to next slide
				_timer.Stop();
				NextSlide();
			}
			return;
		}

		if (_messageLabel.VisibleCharacters < _fullText.Length)
		{
			_typeTimer += delta * _textSpeed;
			_messageLabel.VisibleCharacters = (int)_typeTimer;
		}
	}

	private void ShowTypingText(string text)
	{
		_fullText = text;
		_messageLabel.Text = text;
		_messageLabel.VisibleCharacters = 0;
		_typeTimer = 0f;
	}

	private void ShowSlide()
	{
		//Show next slide and text at the same time
		_background.Texture = GD.Load<Texture2D>(_images[_currentSlide]);
		ShowTypingText(_texts[_currentSlide]);
	}

	private void NextSlide()
	{
		//Move forward 1 indice in the array
		_currentSlide++;

		if (_currentSlide >= _images.Length)
		{
			EmitSignal(SignalName.CutsceneFinished);
			QueueFree();
			return;
		}

		ShowSlide();
		_timer.Start();
	}
}
