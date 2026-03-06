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

    private Timer _messageTimer;
    private Timer _startTimer;
    private RichTextLabel _messageLabel;
    
    public override void _Ready()
    {
        _currentState = TutorialState.Movement;

        _messageLabel = GetNode<RichTextLabel>("CanvasLayer/PanelContainer/MessageLabel");
        _messageTimer = GetNode<Timer>("MessageTimer");

        // Nodes that live in main (scene root is "main")
        var fightMusic = GetNode<AudioStreamPlayer2D>("/root/main/FightMusic");
        
        fightMusic.Play();
        GameController gameController = GetNode<GameController>("/root/main/GameController");
        TowerShip1 tower = GetNode<TowerShip1>("/root/main/TowerShip1");
        tower.Show();
        tower.Weapon = null; // Tower starts without a weapon, player will select after tutorial
        tower.GameOver += GameOver;
        
        GetTree().CreateTimer(2).Timeout += () =>
        {
            _messageLabel.Text = "Welcome to the tutorial! \nUse the left joystick or WASD\n to move the fighter. \n\nPress START or \"C\"  to continue...";
        };


        var fighter = GetNode<Fighter>("/root/main/Fighter");
        var startPosition = GetNode<Marker2D>("StartPosition");   
        fighter.Start(startPosition.Position);

        GetNode<Timer>("StartTimer").Start();                     

        var hud = GetNode<BasicUi>("/root/main/BasicUI");
    }
    public override void _Process(double delta)
    {
        // This is where you can check for player input to advance the tutorial messages
        if (Input.IsActionJustPressed("TutorialContinue"))
        {
            switch(_currentState)
            {
                case TutorialState.Movement:
                    _messageLabel.Text = "Great! Now let's learn how to aim and shoot. \n MOUSE: Left click in the direction you want to shoot\nCONTROLLER: Use the right joystick to aim. Press the Right Trigger to fire your weapon. \n\nPress START or \"C\"  to continue...";
                    _currentState = TutorialState.Shooting;
                    break;
                case TutorialState.Shooting:
                    _messageLabel.Text = "Awesome! Now let's learn how to dash. \nWhile moving: Press the left trigger or SPACEBAR to dash in the direction you're moving.\nDashing through enemies destroys them! Dash or shoot through the enemies! \n\nPress START or \"C\"  to continue...";
                    ShootingExample();
                    _currentState = TutorialState.Dashing;
                    break;
                case TutorialState.Dashing:
                    _messageLabel.Text = "Nice! Finally, let's learn about upgrades. \nAfter enemies are destroyed they will drop scrap. Collect enough scrap and you'll be able to choose an upgrade for your tower and fighter. \nProgress toward upgrades is displayed as the blue bar at the top of the screen. \n\nPress START or \"C\"  to continue...";
                    DashingExample();
                    _currentState = TutorialState.Upgrades;
                    break;
                case TutorialState.Upgrades:
                    _currentState = TutorialState.Complete;
                    break;
                case TutorialState.Complete:
                    _messageLabel.Text = "That's the basics! Defend against the waves of enemies and try to survive as long as you can! \n\nPress START or \"C\"  to start playing!";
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
}
