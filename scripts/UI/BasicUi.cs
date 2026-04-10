using Godot;
using System;

public partial class BasicUi : CanvasLayer
{
	[Export] public PackedScene settingsMenu {get; set;}
	[Export] public PackedScene controlsMenu {get; set;}
	[Signal] public delegate void StartGameEventHandler();
	[Signal] public delegate void ReturnToMenuEventHandler();
	[Signal] public delegate void StartTutorialEventHandler();
	public PackedScene pause;

/*Signal named ReturnToMenu*/
	[Export] public PackedScene UpgradeMenu;
	[Export] public Sprite2D titleCard;
	[Export] public Button focusButton {get; set;}


	private ProgressBar _xpBar;
	private PauseMenu _pauseMenu;
	//progressBar for the shockwave
	private ProgressBar _shockwaveProgressBar;
	private Shockwave _shockwave;
	private Label _shockwaveCountLabel;

	public override void _Ready()
	{
		//Hide nodes in HUD for the start menu to show up
		GetNode<Control>("HUD").Hide();
		Layer = 10;
		_xpBar = GetNode<ProgressBar>("HUD/XPBar");
		
		GD.Print($"settingsMenu: {settingsMenu}");
		GD.Print($"controlsMenu: {controlsMenu}");
		GD.Print($"pause: {pause}");
		// Connect to XP signal
		ConnectXPSignal();
		
		// Start menu should be visible on menu
		GetNode<MarginContainer>("StartMenu").Show();
		titleCard.Show();
		focusButton.GrabFocus();
		
		_shockwaveCountLabel = GetNode<Label>("HUD/ShockwaveCountLabel");
		//Get progress bar node for shockwave
		_shockwaveProgressBar = GetNode<ProgressBar>("HUD/ShockwaveProgressBar");

		// Hiding these UI elements until the shockwave is added
		_shockwaveCountLabel.Hide();
		_shockwaveProgressBar.Hide();



	}

	public override void _Input(InputEvent @event)
	{
		
		if (@event.IsActionPressed("Pause"))
		{
			if (GetNodeOrNull<PauseMenu>("PauseMenu") == null)
			{
				PackedScene pause = GD.Load<PackedScene>("res://scenes/UI/PauseMenu.tscn");
				_pauseMenu = pause.Instantiate<PauseMenu>();

				// When the Pause Menu Queue's itself, call the OnPauseMenuQueueFree method
				_pauseMenu.PauseMenuQueueFree += OnPauseMenuQueueFree;
				AddChild(_pauseMenu);
			}

		}
	}

	public void AddShockwave()
	{
		// Showing the shockwave UI & hooking up appropriate methods.
		_shockwaveCountLabel.Show();
		_shockwaveProgressBar.Show();
		_shockwave = GetNode<Shockwave>("/root/main/Shockwave");
		_shockwave.ShockwaveCooldownChanged += OnShockwaveCooldownChanged;
	}

	private void ConnectXPSignal()
	{
		// Disconnect if already connected
		if (Global.Instance.IsConnected(nameof(Global.XPChanged), new Callable(this, nameof(OnXPChanged))))
		{
			Global.Instance.XPChanged -= OnXPChanged;
		}
		
		Global.Instance.XPChanged += OnXPChanged;
	}

	public override void _ExitTree()
	{
		//remove signal connection because this node is removed
		if (Global.Instance != null)
		{
			Global.Instance.XPChanged -= OnXPChanged;
		}
	}

	public void ResetForNewGame()
	{
		// Ensure signal is connected after getTree.ReloadCurrentScene();
		ConnectXPSignal();
		
		// Reset XP bar visual
		_xpBar.Value = 0;
		_xpBar.MaxValue = Global.Instance.XPMaxForLevelUp;
	}

	private void OnXPChanged(float current, float max)
	{
		/*
		GD.Print("=== XP SIGNAL RECEIVED ===");
		GD.Print($"Current XP: {current}");
		GD.Print($"Max XP: {max}");
		GD.Print($"UpgradeMenuOpen flag: {_upgradeMenuOpen}");
		*/

		// Set xp bar max value to max
		_xpBar.MaxValue = max;
		_xpBar.Value = current;

		if (current >= max)
		{

			Global.Instance.XPLevel ++; // Add 1 to the level count

			GD.Print($"Current XP Level: {Global.Instance.XPLevel}");
			Global.Instance.XPCurrent = 0;

		if (UpgradeMenu != null)
		{
			var upgrade = UpgradeMenu.Instantiate<Control>();
			upgrade.Name = "UpgradeMenu";
			AddChild(upgrade);

		}
			else
			{
				GD.PrintErr("UpgradeMenu PackedScene is NULL!");
			}

			//GD.Print("Increasing XP requirement by 50%");
			Global.Instance.XPMaxForLevelUp *= 1.5f;
		}
	}
	private void OnTutorialButtonPressed()
	{
		GetNode<Control>("StartMenu").Hide();
		titleCard.Hide();

		EmitSignal(SignalName.StartTutorial);
	}
	public void ShowMessage(string text)
	{
		var message = GetNode<Label>("Message");
		message.Text = text;
		message.Show();

		GetNode<Timer>("MessageTimer").Start();
	}

	public async void ShowGameOver()
	{
		GD.Print("BasicUI visible: ", Visible);
		GD.Print("ShowGameOver started");
		if (!IsInsideTree()) return;
		Visible = true;
		// hide Start during game over sequence so it doesn't pop early
		GetNode<MarginContainer>("StartMenu").Hide();
		titleCard.Hide();

		await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
		//if (!IsInsideTree()) return;

		ShowMessage("So close...");

		var messageTimer = GetNode<Timer>("MessageTimer");
		await ToSignal(messageTimer, Timer.SignalName.Timeout);
		if (!IsInsideTree()) return;

		ShowMessage("Game Over");

		messageTimer = GetNode<Timer>("MessageTimer");
		await ToSignal(messageTimer, Timer.SignalName.Timeout);
		if (!IsInsideTree()) return;

		var message = GetNode<Label>("Message");
		message.Text = "Zotarian Escape";
		message.Show();

		// Trigger return to menu (scene reload) in GameController.cs
		EmitSignal(SignalName.ReturnToMenu);

		return;
	}


	private void OnStartButtonPressed()
	{
		var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		menuMusic.Stop(); // instead of menuMusic.StreamPaused = true;
		GD.Print("Menu music stopped, playing: " + menuMusic.Playing);
		GetNode<MarginContainer>("StartMenu").Hide();
		titleCard.Hide();

		//var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
		//menuMusic.StreamPaused = true;

		var cutsceneScene = GD.Load<PackedScene>("res://scenes/UI/IntroCutscene.tscn");
		var cutscene = cutsceneScene.Instantiate<IntroCutscene>();

		cutscene.CutsceneFinished += OnCutsceneFinished;

		AddChild(cutscene);
	}

	private void OnMessageTimerTimeout()
	{
		GetNode<Label>("Message").Hide();
		GD.Print("Message timer hit");
	}

/*********************** Focus Functions For Controller Menu Navigation *****************************/
	public void OnSettingsButtonPressed()
	{	
		//Load the scene here with filepath instead of in the inspector
		//I don't know why the inspector doesn't work, but this does. ???
		settingsMenu = GD.Load<PackedScene>("res://scenes/UI/Settings.tscn");
	
		Settings settings = settingsMenu.Instantiate<Settings>();
		settings.SettingsMenuQueueFree += OnSettingsMenuQueueFree;
		AddChild(settings);
	}

	public void OnControlsButtonPressed()
	{
		//Load the scene here with filepath instead of in the inspector
		controlsMenu = GD.Load<PackedScene>("res://scenes/UI/Controls.tscn");

		Controls control = controlsMenu.Instantiate<Controls>();
		control.ControlMenuQueueFree += OnControlMenuQueueFree;
		AddChild(control);
	}

	private void OnPauseMenuQueueFree()
	{
		if (GetNode<MarginContainer>("StartMenu").IsVisibleInTree() == true)
		{
			focusButton.GrabFocus();
		}
	}
	public void OnControlMenuQueueFree()
	{
		focusButton.GrabFocus();
	}

	public void OnSettingsMenuQueueFree()
	{
		focusButton.GrabFocus();
	}

	public void ShowHUD()
	{
		GetNode<Button>("TutorialButton").Hide();
		GetNode<Control>("HUD").Show();

		// Hide menu UI
		GetNode<MarginContainer>("StartMenu").Hide();
		titleCard.Hide();
	}
	private void OnShockwaveCooldownChanged(float value, float max, int count)
	{

		//set current value of progressbar to visual representation of that number
		_shockwaveProgressBar.MaxValue = max;
		_shockwaveProgressBar.Value = value;
		
		_shockwaveCountLabel.Text = $"x{count}";
	}
	private void OnCutsceneFinished()
	{
		EmitSignal(SignalName.StartGame);
	}
}
