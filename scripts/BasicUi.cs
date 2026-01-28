using Godot;
using System;

public partial class BasicUi : CanvasLayer
{
	[Signal]
	public delegate void StartGameEventHandler();
	[Export] public PackedScene UpgradeMenu;
	private ProgressBar _xpBar;
	
	public override void _Ready()
	{
		//set ui to a high layer so it will not be covered by the background
		Layer = 10;
		//get node progressbar as _xpBar
		_xpBar = GetNode<ProgressBar>("XPBar");
		//Connect the method to the signal in Global.cs
		Global.Instance.XPChanged += OnXPChanged;
		
	}

	private void OnXPChanged(float current, float max)
	{
		_xpBar.MaxValue = max;
		_xpBar.Value = current;

		if (_xpBar.Value >= _xpBar.MaxValue)
		{
			UpgradeMenu.Instantiate<UpgradeMenu>();
		}
	}

	public void ShowMessage(string text)
	{
		var message = GetNode<Label>("Message");
		message.Text = text;
		message.Show();

		GetNode<Timer>("MessageTimer").Start();
	}

	async public void ShowGameOver()
	{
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

		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
		GetNode<Button>("StartButton").Show();
	}
	//public void UpdateXP(int XP)
	//{
		//GetNode<ProgressBar>("XPBar").Value = Global.Instance.XPCurrent/Global.Instance.XPMaxForLevelUp * 100;
	//}

	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnStartButtonPressed()
	{
		GetNode<Button>("StartButton").Hide();
		EmitSignal(SignalName.StartGame);
		GD.Print("Start Button pressed event hit");
	}

	// We also specified this function name in PascalCase in the editor's connection window.
	private void OnMessageTimerTimeout()
	{
		GetNode<Label>("Message").Hide();
		GD.Print("Message timer hit");
	}

	
}
