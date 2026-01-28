using Godot;
using System;

public partial class BasicUi : CanvasLayer
{
	[Signal] public delegate void StartGameEventHandler();
	[Signal] public delegate void ReturnToMenuEventHandler();

/*Signal named ReturnToMenu*/
	[Export] public PackedScene UpgradeMenu;

	private ProgressBar _xpBar;

	public override void _Ready()
	{
		Layer = 10;

		_xpBar = GetNode<ProgressBar>("XPBar");

		// Make sure Global is an AutoLoad so Instance exists before UI ready.
		Global.Instance.XPChanged += OnXPChanged;

		// Start button should be visible on menu
		GetNode<Button>("StartButton").Show();
	}

	private void OnXPChanged(float current, float max)
	{
		_xpBar.MaxValue = max;
		_xpBar.Value = current;

		if (_xpBar.Value >= _xpBar.MaxValue)
		{
			// IMPORTANT: instantiate AND add it to the tree, otherwise it won't appear
			if (UpgradeMenu != null)
			{
				var upgrade = UpgradeMenu.Instantiate<Node>();
				AddChild(upgrade); // or GetTree().CurrentScene.AddChild(upgrade);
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
		GetNode<Button>("StartButton").Hide();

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
		GetNode<Button>("StartButton").Show();
	}

	private void OnStartButtonPressed()
	{
		GetNode<Button>("StartButton").Hide();
		EmitSignal(SignalName.StartGame);
		GD.Print("Start Button pressed event hit");
	}

	private void OnMessageTimerTimeout()
	{
		GetNode<Label>("Message").Hide();
		GD.Print("Message timer hit");
	}
}
