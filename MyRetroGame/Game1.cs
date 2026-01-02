using System;
using System.Diagnostics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyRetroGame;
class Character
{
    //public int MaxHP;
    //public int CurrentHP;
}
public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    enum GameState{Title,Battle}
    GameState currentGameState = GameState.Title;
    int menuIndex = 0;
    string[] titleMenuOptions =
    {
        "Start Battle",
        "Load",
        "Quit"
    };
    string[] battleMenuOptions =
    {
        "Attack",
        "Skill",
        "Item",
        "Run"
    };
    KeyboardState previousKeyboard;
    Player player;
    Player enemy;
    SpriteFont font;

    enum BattleTurn{ RollingInitiative,PlayerTurn,EnemyTurn }

    BattleTurn currentBattleTurn = BattleTurn.RollingInitiative;

    Random rng = new Random();
    int playerInitiative;
    int enemyInitiative;

    string battleMessageEnemy = "";
    string battleMessagePlayer = "";
    string battleMessageIniative ="";
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        player = new Player("Hero", 100, 20, 5);
        enemy  = new Player("Slime", 50, 10, 2);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        font = Content.Load<SpriteFont>("DefaultFont");
        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        
      KeyboardState currentKeyboard = Keyboard.GetState();

        switch (currentGameState)
        {
            case GameState.Title:
                UpdateTitleMenu(currentKeyboard);
            break;

            case GameState.Battle:
                UpdateBattleMenu(currentKeyboard);
            break;
        }
  
        previousKeyboard = currentKeyboard;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();

        switch (currentGameState)
        {
            case GameState.Title:
                DrawTitleMenu();
                break;

            case GameState.Battle:
                DrawBattleMenu();
                break;
        }

        _spriteBatch.End();
        base.Draw(gameTime);
    }
 
    void UpdateTitleMenu(KeyboardState currentKeyboard) // The Eraser Lives In Update
    {
        if (IsKeyPressed(currentKeyboard, Keys.Down))
            menuIndex = (menuIndex + 1) % titleMenuOptions.Length;

        if (IsKeyPressed(currentKeyboard, Keys.Up))
            menuIndex = (menuIndex - 1 + titleMenuOptions.Length) % titleMenuOptions.Length;

        if (IsKeyPressed(currentKeyboard, Keys.Enter))
        {
            if (menuIndex == 0)
            {
                menuIndex = 0;
                currentGameState = GameState.Battle;
            }
            else
            {
                Exit();
            }
        }
    }

    void UpdateBattleMenu(KeyboardState currentKeyboard)// The Eraser Lives In Update
    {
        
        if (currentBattleTurn == BattleTurn.RollingInitiative)
        {
            RollInitiative();
            return;
        }
            // Enemy acts automatically
        if (currentBattleTurn == BattleTurn.EnemyTurn)
        {
            EnemyAttack();
            return;
        }
         // Player input only during PlayerTurn
        if (currentBattleTurn != BattleTurn.PlayerTurn)
            return;

        //var keyboard = Keyboard.GetState();

        if (IsKeyPressed(currentKeyboard, Keys.Right))
            menuIndex = (menuIndex + 1) % battleMenuOptions.Length;

        if (IsKeyPressed(currentKeyboard, Keys.Left))
            menuIndex = (menuIndex - 1 + battleMenuOptions.Length) % battleMenuOptions.Length;

        if (IsKeyPressed(currentKeyboard, Keys.Enter))
        {
            // Battle logic comes later
            HandlePlayerMenuSelection();
        }

        switch (currentBattleTurn)
        {
            case BattleTurn.RollingInitiative:
            // Already handled when battle starts
            RollInitiative();
            break;

            case BattleTurn.PlayerTurn:
            // Wait for player input (menus will hook here later)
            break;

            case BattleTurn.EnemyTurn:
            EnemyAttack();
            break;
        }
        //Clears Battle Message with Backspace
        if (IsKeyPressed(Keyboard.GetState(), Keys.Back))
       {
            battleMessageEnemy = "";
            battleMessagePlayer = "";
            battleMessageIniative = "";
        }
            
    }

    // =====================
    // Menu Draw Methods
    // =====================
    void DrawTitleMenu()
    {
        for (int i = 0; i < titleMenuOptions.Length; i++)
        {
            Color color = i == menuIndex ? Color.Yellow : Color.White;
            _spriteBatch.DrawString(font, titleMenuOptions[i],
                new Vector2(100, 100 + i * 30), color);
        }
    }

    void DrawBattleMenu()
    {
        _spriteBatch.DrawString(font,
            $"{player.Name} HP: {player.CurrentHP}/{player.MaxHP}",
            new Vector2(625, 350), Color.White);

        _spriteBatch.DrawString(font,
            $"{enemy.Name} HP: {enemy.CurrentHP}/{enemy.MaxHP}",
            new Vector2(20, 20), Color.White);

        for (int i = 0; i < battleMenuOptions.Length; i++)
        {
            if (i < 2)
            {
                //Attack and Skill
                Color color = i == menuIndex ? Color.Cyan : Color.White;
                _spriteBatch.DrawString(font, battleMenuOptions[i],
                new Vector2(625 + i * 100, 375), color);
            }
            else
            {
                Color color = i == menuIndex ? Color.Cyan : Color.White;
                _spriteBatch.DrawString(font, battleMenuOptions[i],
                new Vector2(425 + i * 100, 425), color);
            }

        }
        // _spriteBatch.DrawString(font,
        //     $"Initiative: Player {playerInitiative} vs Enemy {enemyInitiative}",
        //     new Vector2(300, 40),Color.Gray);

        _spriteBatch.DrawString(font,
            $"Turn: {currentBattleTurn}",
            new Vector2(350, 10),Color.Gray);
        Color menuColor = currentBattleTurn == BattleTurn.PlayerTurn
        ? Color.White
        : Color.Gray;

        Rectangle messageBox = new Rectangle(20, 350, 600, 80);

        //_spriteBatch.Draw(pixel, messageBox, Color.DarkSlateGray * 0.8f);
        _spriteBatch.DrawString(font,battleMessagePlayer,new Vector2(30, 430),Color.White);
        _spriteBatch.DrawString(font,battleMessageEnemy,new Vector2(30, 450),Color.White);
        _spriteBatch.DrawString(font,battleMessageIniative,new Vector2(300, 40),Color.White);
        
    }

    // =====================
    // Input Helper
    // =====================
    bool IsKeyPressed(KeyboardState current, Keys key)
    {
        return current.IsKeyDown(key) && !previousKeyboard.IsKeyDown(key);
    }

    void RollInitiative()
    {
        playerInitiative = rng.Next(1, 21);
        enemyInitiative = rng.Next(1, 21);
        SetBattleMessageIniative($"Initiative: Player {playerInitiative} vs Enemy {enemyInitiative}");
        if (playerInitiative >= enemyInitiative)
            currentBattleTurn = BattleTurn.PlayerTurn;
        else
            currentBattleTurn = BattleTurn.EnemyTurn;
    }

    void PlayerAttack()
    {
        KeyboardState currentKeyboardState = Keyboard.GetState();
        int damage = Math.Max(1, player.Attack - enemy.Defense);
        enemy.TakeDamage(damage);
        SetBattleMessagePlayer($"{player.Name} attacks for {damage} damage!");
        battleMessageIniative = "";
        currentBattleTurn = BattleTurn.EnemyTurn;
    }

    void EnemyAttack()
    {
        int damage = Math.Max(1, enemy.Attack - player.Defense);
        SetBattleMessageEnemy($"{enemy.Name} attacks for {damage} damage! Press space to Continue");
        if (IsKeyPressed(Keyboard.GetState(), Keys.Space))
        {
            player.TakeDamage(damage);
            battleMessageEnemy = "";
            battleMessagePlayer = "";
            currentBattleTurn = BattleTurn.PlayerTurn;
        }  
    }

    void HandlePlayerMenuSelection()
    {
        switch (menuIndex)
        {
            case 0: // Attack
                PlayerAttack();
                break;

            case 1: // Skill
                // Future
                break;

            case 2: // Defend
                // Future
                break;

            case 3: // Item
                // Future
                break;
        }
    }
    void SetBattleMessagePlayer(string message)
    {
        battleMessagePlayer = message;
    }
        void SetBattleMessageEnemy(string message)
    {
        battleMessageEnemy = message;
    }
        void SetBattleMessageIniative(string message)
    {
        battleMessageIniative = message;
    }
    
}
