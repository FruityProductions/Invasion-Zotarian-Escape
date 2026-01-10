using Godot;
using System;

public partial class BasicUi : CanvasLayer
{
	[Signal]
	public delegate void StartGameEventHandler();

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
	public void UpdateXP()
	{
		float percentage = Global.Instance.XPCurrent/Global.Instance.XPMaxForLevelUp * 100;
		GetNode<ProgressBar>("XPBar").Value = percentage;
	}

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
