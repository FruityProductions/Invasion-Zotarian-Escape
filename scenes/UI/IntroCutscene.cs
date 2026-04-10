using Godot;
using System;

public partial class IntroCutscene : Control
{
	[Signal]
	public delegate void CutsceneFinishedEventHandler();
	
	private AudioStreamPlayer2D _introTrack;
	private TextureRect _background;
	private RichTextLabel _messageLabel;
	private Timer _timer;

	private string[] _images =
	{
		"res://assets/LevelArt/Pixelated Main.png",
		"res://assets/Cutscene/MoonExplode.jpg",
		"res://assets/Cutscene/spaceFleet.jpg",
	};

	private string[] _texts =
	{
		"It's a peaceful day on Elysium. A fresh, warm breeze flows through the space station. The crew of the Asfalia gather around, making final preparations for their 200 year journey to Wolf 1069 b, a known habitable planet 31 light years away from Terra.",
		"As they prepare the massive colony ship for the arrival of colonists in the coming weeks, an announcement comes over the Station's P.A. System. WARNING: BRACE FOR IMPACT.",
		"An asteroid the size of a dwarf planet impacts Luna, set in motion by alien invaders. The station, battered with debris, begins falling to Terra. With no colonists on board, and a fully prepared ship, the crew is left with one option:\n\nEscape",
	};

	private int _currentSlide = 0;

	private double _textSpeed = 15f;
	private double _typeTimer;
	private string _fullText = "";

	public override void _Ready()
	{
		_introTrack = GetNode<AudioStreamPlayer2D>("IntroTrack");
		_background = GetNode<TextureRect>("TextureRect");
		_messageLabel = GetNode<RichTextLabel>("RichTextLabel");
		_timer = GetNode<Timer>("Timer");

		_timer.Timeout += NextSlide;

		_introTrack.Play();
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
			SetProcess(false);
			EmitSignal(SignalName.CutsceneFinished);
			QueueFree();
			return;
		}
		ShowSlide();
		_timer.Start();
	}
}
