using Godot;
using System;
using System.Diagnostics;

public partial class Tutorial : Node
{
    public PackedScene EnemyScene { get; set; }
    private enum TutorialState
    {
        Movement, 
        Shooting,
        Dashing,
        Upgrades,
        Complete
    };
    private TutorialState _currentState;
    private int _XP;
    private float _textSpeed = 30f;// Characters per second for tutorial text. 
    private float _typeTimer; //Timer to track when to add the next character to the tutorial message
    private string _fullText = "";//placeholder for text to be displayed in the tutorial messages

    private RichTextLabel _messageLabel;// Reference to the label that displays tutorial messages. This is used in the ShowTypingText function to create the typing effect.
    
    public override void _Ready()
    {
        _currentState = TutorialState.Movement;

        _messageLabel = GetNode<RichTextLabel>("CanvasLayer/PanelContainer/MessageLabel");

        var menuMusic = GetNode<AudioStreamPlayer>("/root/main/MenuMusic");
        menuMusic?.Stop();
        var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
        fightMusic.Play();
        GameController gameController = GetNode<GameController>("/root/main/GameController");
        TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
        tower.Show();
        tower.GameOver += GameOver;


        var machineGunScene = GD.Load<PackedScene>("res://scenes/Weapons/Tower/MachineGun.tscn");
        tower.EquipWeapon(machineGunScene);
        
        //First message shows automatically when the level starts.
        GetTree().CreateTimer(.2).Timeout += () =>
        {
            ShowTypingText("Welcome to the tutorial! \n\nUse the left joystick or WASD to move the fighter. \n\nPress START or \"C\"  to continue...");
        };


        var fighter = GetNode<Fighter>("/root/main/Fighter");
        var startPosition = GetNode<Marker2D>("StartPosition");   
        fighter.Start(startPosition.Position);

        GetNode<Timer>("StartTimer").Start();                     

        var hud = GetNode<BasicUi>("/root/main/BasicUI");
    }
    public override void _Process(double delta)
    {
        if (_messageLabel.VisibleCharacters < _fullText.Length)
        {
            _typeTimer += (float)delta * _textSpeed;
            _messageLabel.VisibleCharacters = (int)_typeTimer;
        }
        // This checks for player input and moves to the next tutorial message and section when the player presses the continue button (START or "C").
        if (Input.IsActionJustPressed("TutorialContinue"))
        {
            switch(_currentState)
            {
                case TutorialState.Movement:
                    ShowTypingText("Great! Now let's learn how to aim and shoot. \n\n MOUSE: LEFT CLICK in the direction you want to shoot\n\nCONTROLLER: Use the RIGHT JOYSTICK to aim. \nPress the RIGHT TRIGGER to fire your weapon. \n\nPress START or \"C\"  to continue...");
                    _currentState = TutorialState.Shooting;
                    break;
                case TutorialState.Shooting:
                    ShowTypingText("Awesome! Now let's learn how to dash. \n\nWhile moving: Press the LEFT TRIGGER or SPACEBAR to dash in the direction you're moving.\nDashing through enemies destroys them! Dash or shoot through the enemies! \n\nPress START or \"C\"  to continue...");
                    ShootingExample();
                    _currentState = TutorialState.Dashing;
                    break;
                case TutorialState.Dashing:
                    ShowTypingText("Nice! Finally, let's learn about upgrades. \n\nAfter enemies are destroyed they will drop scrap. \nCollect enough scrap and you'll be able to choose an upgrade for your tower and fighter. \nProgress toward upgrades is displayed as the blue bar at the top of the screen. \n\nPress START or \"C\"  to continue...");
                    DashingExample();
                    _currentState = TutorialState.Upgrades;
                    break;
                case TutorialState.Upgrades:
                    _currentState = TutorialState.Complete;
                    break;
                case TutorialState.Complete:
                    ShowTypingText("That's the basics! Defend against the waves of enemies and try to survive as long as you can! \n\nPress START or \"C\"  to start playing!");
                    GameController gameController = GetNode<GameController>("/root/main/GameController");
                    gameController.LoadNextLevel();
                    break;
            };
        }
    }

    private void GameOver()
    {
        //During the tutorial, GameOver will just reset the tower's health and restart the tutorial.
        TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
        tower.currentHealth = tower.MaxHealth;
        return;
    }
    private void ShootingExample()
    {
        // Spawn some enemies to shoot at
        EnemyScene = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderPurple.tscn");
        for (int i = 0; i < 2; i++)
        {
            var enemyInstance = EnemyScene.Instantiate<Enemy>();
            enemyInstance.Position = new Vector2(200 + i * 100, 50);
            GetTree().CurrentScene.AddChild(enemyInstance);
        }
    }
    private void DashingExample()
    {
        // Spawn some enemies to dash through
        EnemyScene = GD.Load<PackedScene>("res://scenes/Characters/Enemies/SpiderPurple.tscn");
        for (int i = 0; i < 5; i++)
        {
            var enemyInstance = EnemyScene.Instantiate<Enemy>();
            enemyInstance.Position = new Vector2(200 + i * 100, 50);
            GetTree().CurrentScene.AddChild(enemyInstance);
        }
    }
    private void ShowTypingText(string text)
    {
        _fullText = text;
        _messageLabel.Text = text;
        _messageLabel.VisibleCharacters = 0;
        _typeTimer = 0f;
    }
}
