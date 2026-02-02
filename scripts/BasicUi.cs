using Godot;
using System;

public partial class BasicUi : CanvasLayer
{
	[Signal] public delegate void StartGameEventHandler();
	[Signal] public delegate void ReturnToMenuEventHandler();

/*Signal named ReturnToMenu*/
	[Export] public PackedScene UpgradeMenu;
	[Export] public Sprite2D titleCard;

	private ProgressBar _xpBar;

	public override void _Ready()
	{
		Layer = 10;

		_xpBar = GetNode<ProgressBar>("XPBar");

		// Make sure Global is an AutoLoad so Instance exists before UI ready.
		Global.Instance.XPChanged += OnXPChanged;

		// Start menu should be visible on menu
		GetNode<MarginContainer>("StartMenu").Show();
		titleCard.Show();
	}

private void OnXPChanged(float current, float max)
{
	// Update XP bar
	_xpBar.MaxValue = max;
	_xpBar.Value = current;
	
	// Check if player leveled up
	if (current >= max)
	{
		GD.Print("Level up! Creating upgrade menu...");
		
		// Reset XP before creating menu to prevent infinite loop
		Global.Instance.XPCurrent = 0;
		
		// Create and show upgrade menu
		if (UpgradeMenu != null)
		{
			var upgrade = UpgradeMenu.Instantiate<Node>();
			AddChild(upgrade);
			
			// Pause game while upgrade menu is open
			GetTree().Paused = true;
		}
		else
		{
			GD.PrintErr("UpgradeMenu PackedScene is not assigned!");
		}
	}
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
		// hide Start during game over sequence so it doesn't pop early
		GetNode<MarginContainer>("StartMenu").Hide();
		titleCard.Hide();

		await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);
		ShowMessage("So close...");

		var messageTimer = GetNode<Timer>("MessageTimer");
		await ToSignal(messageTimer, Timer.SignalName.Timeout);

		ShowMessage("Game Over");
		messageTimer = GetNode<Timer>("MessageTimer");
		await ToSignal(messageTimer, Timer.SignalName.Timeout);

		var message = GetNode<Label>("Message");
		message.Text = "Zotarian Escape";
		message.Show();

		// Tell GameController to unload/reset the level(s) by emitting signal to run GameController.ReturnToMenu()
		EmitSignal(SignalName.ReturnToMenu);

		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		GetNode<MarginContainer>("StartMenu").Show();
		titleCard.Show();
	}

	private void OnStartButtonPressed()
	{
		GetNode<MarginContainer>("StartMenu").Hide();
		titleCard.Hide();

		_xpBar.Show();          // ensure visible
		_xpBar.ZIndex = 100;   // ensure on top

		EmitSignal(SignalName.StartGame);
	}


	private void OnMessageTimerTimeout()
	{
		GetNode<Label>("Message").Hide();
		GD.Print("Message timer hit");
	}
}
