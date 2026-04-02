using Godot;
using System;

public partial class FighterSelectionMenu : Control
{
	[Export] public PackedScene FighterWeapon1Scene;
	[Export] public PackedScene FighterWeapon2Scene;
	[Export] public PackedScene FighterWeapon3Scene;

	[Export] Button focusButton {get; set;}	
	
	//Fightership is now assigned in the 
	// [Export] public FighterShip1 FighterShip;
	
	// When player 1 presses continue - emit this signal
	//GameController listens to this signal to equip weapon
	[Signal]
	public delegate void WeaponConfirmedEventHandler(PackedScene weaponScene);
	
	//UI labels
	private Label _title1;
	private Label _description1;
	private Label _title2;
	private Label _description2;
	private Label _title3;
	private Label _description3;
	
	//Buttons for weapon selection and confirmation
	[Export] private Button _weapon1Btn;
	[Export] private Button _weapon2Btn;
	[Export] private Button _weapon3Btn;
	[Export] private Button _confirmBtn;

	// Number to decide which type of upgrade is added to Global Upgrades list
	private int _num;
	
	//Store currently selected weapon here
	private PackedScene _selectedWeaponScene;


	public override void _Ready()
	{
		focusButton.GrabFocus();

		//_weapon1Btn = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/WeaponSelection1/Weapon1Button");
		//_weapon2Btn = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/WeaponSection2/Weapon2Button");
		//_weapon3Btn = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/WeaponSection3/Weapon3Button");
		//_confirmBtn = GetNode<Button>("MarginContainer/MarginContainer/MarginContainer/VBoxContainer/HBoxContainer/ConfirmButton");
		
		_weapon1Btn.Pressed += () => 
		{
			_num = 1;
			GD.Print($"Weapon {_num} pressed");
		};
		_weapon2Btn.Pressed += () =>
		{
			_num = 2;
			GD.Print($"Weapon {_num} pressed");
		} ;
		_weapon3Btn.Pressed += () => 
		{
			_num = 3;
			GD.Print($"Weapon {_num} pressed");
		};
		//set labels and descriptions to variables to assign values later
		_title1 = _weapon1Btn.GetNode<Label>("MarginContainer/VBoxContainer/Title1");
		_description1 = _weapon1Btn.GetNode<Label>("MarginContainer/VBoxContainer/Description1");
		_title2 = _weapon2Btn.GetNode<Label>("MarginContainer/VBoxContainer/Title2");
		_description2 = _weapon2Btn.GetNode<Label>("MarginContainer/VBoxContainer/Description2");
		_title3 = _weapon3Btn.GetNode<Label>("MarginContainer/VBoxContainer/Title3");
		_description3 = _weapon3Btn.GetNode<Label>("MarginContainer/VBoxContainer/Description3");
		
		// Toggle behavior ONLY for weapon buttons
		_weapon1Btn.ToggleMode = true;
		_weapon2Btn.ToggleMode = true;
		_weapon3Btn.ToggleMode = true;
		
		// Confirm button is NOT toggle mode
		_confirmBtn.ToggleMode = false;
		
		//connect button press events to their methods
		//when a weapon button is pressed, call SelectWeapon with that weapon's scene
		_weapon1Btn.Pressed += () => SelectWeapon(FighterWeapon1Scene, _weapon1Btn);
		_weapon2Btn.Pressed += () => SelectWeapon(FighterWeapon2Scene, _weapon2Btn);
		_weapon3Btn.Pressed += () => SelectWeapon(FighterWeapon3Scene, _weapon3Btn);
		_confirmBtn.Pressed += ConfirmSelection;
		
		//Text for buttons
		_title1.Text = "Missile Launcher";
		_description1.Text = "Low fire rate. High damage.";
		_title2.Text = "Machine Gun";
		_description2.Text = "High fire rate. Low damage.";
		_title3.Text = "Laser Cannon";
		_description3.Text = "Fast Line attack. Low damage";
	}

	public void Open()
	{
		//Show();
	}

	//Handles weapon button clicks
	//deselect all button, then select the one that was pressed
	//store selected weapon in scene to use later
	private void SelectWeapon(PackedScene scene, Button pressed)
	{
		_weapon1Btn.ButtonPressed = false;
		_weapon2Btn.ButtonPressed = false;
		_weapon3Btn.ButtonPressed = false;
		//select only button that was pressed
		pressed.ButtonPressed = true;
		_selectedWeaponScene = scene;
	}

//after confirm is selected set game up for gameplay
	private void ConfirmSelection()
	{
		//If no weapon is selected, do not continue with gameplay
		if (_selectedWeaponScene == null)
		{
			GD.Print("No weapon selected");
			return;
		}
		
		// Grabbing fighter so we can change the sprite based on the selected input
		Fighter fighter = GetTree().CurrentScene.GetNode<Fighter>("Fighter");
		AnimatedSprite2D sprite = fighter.GetNode<AnimatedSprite2D>("AnimatedSprite2D");




		// Upgrade that will be added to the Upgrades List based on which turret is added.
		if (_num == 1)
		{
			AutoFighterUpgrade upgrade = new AutoFighterUpgrade();
			upgrade.Level = 1;
			Global.Instance.Upgrades.Add(upgrade);
			sprite.Animation = "AutoCannon";

		}
		else if (_num == 2)
		{
			MachineFighterUpgrade upgrade = new MachineFighterUpgrade();
			upgrade.Level = 1;
			Global.Instance.Upgrades.Add(upgrade);
			sprite.Animation = "MachineGun";
		
			}
		else if (_num == 3)
		{
			LaserFighterUpgrade upgrade = new LaserFighterUpgrade();
			upgrade.Level = 1;
			Global.Instance.Upgrades.Add(upgrade);	
			sprite.Animation = "Laser";
	
			}

		// Hide menu 
		Hide();
				
		//Emit signal
		EmitSignal(SignalName.WeaponConfirmed, _selectedWeaponScene);
		// Clear menu from screen
		QueueFree();
	}
}
