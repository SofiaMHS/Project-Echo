using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Timers;

namespace Echo
{
    public class Game1 : Game
    {
        /// <summary>
        /// enum for Game State
        /// </summary>
        public enum GameState
        {
            TitleScreen,
            DifficultySelect,
            Gameplay,
            PauseMenu,
            Instructions,
            GameOver
        }

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Camera camera; 

        private Player player; 

        private List<Enemy> enemies;

        private List<Projectile> projectiles;

        private DifficultyManager difficulty = new DifficultyManager();

        private Random random;

        // Current game state
        private GameState currentState = GameState.TitleScreen;

        // Boolean for God Mode
        private bool godMode = false;

        // Main font
        private SpriteFont font;

        // Background position
        private Rectangle backgroundPosition;

        // Window width and height
        private int windowWidth;
        private int windowHeight;

        // Title screen texture
        private Texture2D titleScreen;

        // Difficulty select elements
        private List<Button> diffSelect = new List<Button>();

        // Instructions screen elements
        private Button back;

        // GUI Elements
        private SpriteFont uiFont;
        private Texture2D health;
        private Texture2D basicWeapon;
        private Texture2D doubleWeapon;
        private Texture2D shotgun;
        private Texture2D inventory;
        private List<Button> GUI = new List<Button>();

        // Pause-related UI elements
        private Texture2D pause;
        private List<Button> pauseMenu = new List<Button>();

        // Player texture
        private Texture2D playerTexture;

        // Variable for maximum number of enemies at one time and texture
        private int maxEnemies = 5;
        private Texture2D enemyTexture;

        // Set the number of collectibles
        private int collectiblesToSpawn = 3;

        // Current and previous keyboard state
        private KeyboardState kbState;
        private KeyboardState prevKbState;

        // Timers
        private double invincibilityTimer;
        private double cooldown;

        // Tile map and tiles
        private Map tileMap;
        private Texture2D tile;

        // HighScore manager
        private HighScore highScore;

        // Property for projectile texture
        public static Texture2D PixelTexture { get; private set; }


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            // Set the window to full screen
            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
            _graphics.IsFullScreen = true;
        }

        /// <summary>
        /// Method to determine if a key has been pressed and then
        /// released once
        /// </summary>
        /// <param name="key"></param>
        /// <param name="kbState"></param>
        /// <returns></returns>
        private bool SingleKeyPress(Keys key, KeyboardState kbState)
        {
            kbState = Keyboard.GetState();
            //if the key has been pressed once, then the current keyboard state
            //is stored in the previous keyboard state, and the method returns true
            if (kbState.IsKeyDown(key) && prevKbState.IsKeyUp(key))
            {
                return true;
            }
            //if the key was not pressed once, then the keyboard state is saved as well,
            //but the method returns true
            else
            {
                return false;
            }

        }

        private void Reset()
        {
            // Set the timers for the gameplay
            invincibilityTimer = 2;
            cooldown = 1000000000;

            // Initialize random number generator
            random = new Random();

            // Initialize the player object
            player = new Player(playerTexture, new Rectangle(0, 0, 0, 0), windowWidth, windowHeight, PlayerState.FaceSouth);
            player.Center();
            player.Lives = 3;

            // Initialize enemies list
            enemies = new List<Enemy>();

            // Initial spawn of collectibles
            SpawnCollectibles(collectiblesToSpawn);
        }


        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            //window width and height are set to preset screen width and height
            windowWidth = _graphics.GraphicsDevice.Viewport.Width;
            windowHeight = _graphics.GraphicsDevice.Viewport.Height;
            
            // Initialize the timers for the gameplay
            invincibilityTimer = 2;
            cooldown = 1000000000;

            // Initialize random number generator
            random = new Random();

            // Initialize the player object
            player = new Player(playerTexture, new Rectangle(0, 0, 0, 0), windowWidth, windowHeight, PlayerState.FaceSouth);
            player.Center();
            player.Lives = 3;

            // Initialize a HighScore() object to track highscores and save all highscores to file as zero
            highScore = new HighScore();
            highScore.SaveScore(0, 0, 0);

            // Initialize enemies list
            enemies = new List<Enemy>();

            // Initial spawn of collectibles
            SpawnCollectibles(collectiblesToSpawn);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Loading the camera for following the player
            camera = new Camera(windowWidth, windowHeight); 

            // Loading the tilemap
            tileMap = new Map(windowWidth, windowHeight);
            tile = this.Content.Load<Texture2D>("floor");
            tileMap.AddTile(tile);

            // Loading the title screen and UI font
            titleScreen = this.Content.Load<Texture2D>("echoTitleScreen");
            uiFont = this.Content.Load<SpriteFont>("uiFont");

            // Loading difficulty select screen
            diffSelect.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - 500 * 3 / 2 - 20, windowHeight / 2 - 300 / 2, 500, 300), 
                "EASY", uiFont, Color.White, null, Color.DarkCyan, true));
            diffSelect[0].OnLeftButtonClick += this.EasyMode;

            diffSelect.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - 500 / 2, windowHeight / 2 - 300 / 2, 500, 300), 
                "MEDUIM", uiFont, Color.White, null, Color.DarkCyan, true));
            diffSelect[1].OnLeftButtonClick += this.MediumMode;

            diffSelect.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 + 500 / 2 + 20, windowHeight / 2 - 300 / 2, 500, 300), 
                "HARD", uiFont, Color.White, null, Color.DarkCyan, true));
            diffSelect[2].OnLeftButtonClick += this.HardMode;

            // Instructions button on difficulty screen
            diffSelect.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth - 320, windowHeight - 120, 300, 100),
                "INSTRUCTIONS", uiFont, Color.White, null, Color.DarkCyan, true));
            diffSelect[3].OnLeftButtonClick += this.Instructions;

            // Loading instructions screen
            back = new Button(_graphics.GraphicsDevice, new Rectangle(20, 20, 300, 100), "BACK", uiFont, Color.White, null, Color.DarkCyan, true);
            back.OnLeftButtonClick += this.BackFromInstructions;

            // Loading GUI elements
            health = this.Content.Load<Texture2D>("health");
            basicWeapon = this.Content.Load<Texture2D>("basicWeapon");
            doubleWeapon = this.Content.Load<Texture2D>("doubleWeapon");
            shotgun = this.Content.Load<Texture2D>("shotgun");
            inventory = this.Content.Load<Texture2D>("inventory");
            pause = this.Content.Load<Texture2D>("pause");

            // Pause button
            GUI.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth - pause.Width - 20, 20, pause.Width, pause.Height), 
                "", uiFont, Color.White, pause, Color.White, true));
            GUI[0].OnLeftButtonClick += this.PauseGame;

            // Button for basic weapon in inventory
            GUI.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - basicWeapon.Width * 2, windowHeight - basicWeapon.Height - 20, shotgun.Width, shotgun.Height), 
                "", uiFont, Color.White, basicWeapon, Color.White, true));
            GUI[1].OnLeftButtonClick += this.SwitchToBasic;

            // Button for double-directional weapon in inventory
            GUI.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - basicWeapon.Width / 2, windowHeight - basicWeapon.Height - 20, shotgun.Width, shotgun.Height), 
                "", uiFont, Color.White, doubleWeapon, Color.White, false));
            GUI[2].OnLeftButtonClick += this.SwitchToDouble;

            // Button for shotgun weapon in inventory
            GUI.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - basicWeapon.Width / 2 + basicWeapon.Width * 3 /2, windowHeight - basicWeapon.Height - 20, shotgun.Width, shotgun.Height), 
                "", uiFont, Color.White, shotgun, Color.White, false));
            GUI[3].OnLeftButtonClick += this.SwitchToShotgun;

            // Loading the pause menu buttons
            pauseMenu.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - 350, 300, 700, 100), "RESUME", uiFont, Color.White, null, Color.DarkCyan, true));
            pauseMenu[0].OnLeftButtonClick += this.ResumeGame;
            pauseMenu.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - 350, 410, 700, 100), "GOD MODE ON/OFF", uiFont, Color.White, null, Color.DarkCyan, true));
            pauseMenu[1].OnLeftButtonClick += this.GodMode;
            pauseMenu.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - 350, 520, 700, 100), "CONTROLS", uiFont, Color.White, null, Color.DarkCyan, true));
            pauseMenu[2].OnLeftButtonClick += this.Instructions;
            pauseMenu.Add(new Button(_graphics.GraphicsDevice, new Rectangle(windowWidth / 2 - 350, 630, 700, 100), "EXIT TO TITLE", uiFont, Color.White, null, Color.DarkCyan, true));
            pauseMenu[3].OnLeftButtonClick += this.ExitToTitle;

            // Loading player and enemy textures
            playerTexture = this.Content.Load<Texture2D>("playerSpritesheet");
            enemyTexture = this.Content.Load<Texture2D>("playerSpritesheet");

            // Loading pixel texture for projectile
            PixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            PixelTexture.SetData(new Color[] { Color.White });

            // Loading texture for collectible
            Collectible.Texture = this.Content.Load<Texture2D>("Orb");

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            // Switch statement for the game state using the currentState enum variable
            switch (currentState)  
            {
                // UPDATE THE TITLE SCREEN
                case GameState.TitleScreen:

                    // Start the game, once 'Enter' is pressed
                    if (SingleKeyPress(Keys.Enter, kbState))
                    {
                        Reset();
                        currentState = GameState.DifficultySelect;
                    }

                    break;

                // UPDATE DIFFICULTY SELECTION
                case GameState.DifficultySelect:

                    // Update buttons in difficulty selection
                    foreach (Button button in diffSelect)
                    {
                        
                        button.Update(gameTime);
                    }

                    break;

                // UPDATE GAMEPLAY
                case GameState.Gameplay:

                    invincibilityTimer -= gameTime.ElapsedGameTime.TotalSeconds;
                    cooldown -= gameTime.ElapsedGameTime.TotalSeconds;

                    // Update player and player animation
                    player.Update(gameTime);
                    player.UpdateAnimation(gameTime);

                    foreach (Enemy enemy in enemies.ToList())
                    {
                        // Check collisions between the enemy and the player once the initial invincibilityTimer runs out
                        if (enemy.CheckCollision(player) && (invincibilityTimer < 0 || cooldown < 0))
                        {
                            // If god mode is not on...
                            if (!godMode)
                            {
                                // Decrement player lives on collision
                                player.Lives -= enemy.Strength;

                                // Set the cooldown to 5
                                invincibilityTimer = 1000000000;
                                cooldown = 5;
                            }
                        }
                    }

                    // Spawn enemies randomly
                    for (int i = enemies.Count; i < maxEnemies; i++)
                    {
                        // Generate random position for the enemy
                        Vector2 randomPosition = new Vector2(random.Next(0, windowWidth), random.Next(0, windowHeight));

                        // Randomly choose the starting state for the enemy
                        EnemyState startingState = random.Next(0, 2) == 0 ? EnemyState.WalkWest : EnemyState.WalkEast;

                        // Create a new enemy
                        Enemy enemy = new Enemy(enemyTexture, randomPosition, windowWidth, windowHeight, startingState, player, difficulty.LoadEnemyChances());

                        // Add the enemy to the list
                        enemies.Add(enemy);
                    }

                    // Update enemies
                    foreach (Enemy enemy in enemies.ToList())
                    {
                        enemy.Update(gameTime);
                        
                        // Handle death animation
                        if (enemy.State == EnemyState.DieWest && enemy.State == EnemyState.DieEast)
                        {
                            enemy.UpdateDeathAnimation(gameTime);
                        }
                        else
                        {
                            enemy.UpdateWalkAnimation(gameTime);
                        }

                        // Remove enemy if its dead
                        if (!enemy.IsAlive)
                        {
                            enemies.Remove(enemy);
                        }
                    }

                    
                    // Checking for collisions between enemies and projectiles
                    List<Projectile> playerProjectiles = player.GetProjectiles();
                    foreach (Enemy enemy in enemies.ToList())
                    {
                        foreach (Projectile projectile in playerProjectiles.ToList())
                        {
                            if (enemy.CheckProjectileCollision(projectile))
                            {
                                if (enemy.State == EnemyState.WalkWest)
                                {
                                    // Handle enemy collision with projectile if they are facing west
                                    enemy.State = EnemyState.DieWest;
                                }
                                else
                                {
                                    // Handle enemy collision with projectile if they are facing east
                                    enemy.State = EnemyState.DieEast;
                                }

                                // Adding up the score for each killed enemysd
                                player.Score += 100;
                            }
                        }
                    }


                    // Updating collectibles
                    foreach (Collectible collectible in Collectible.collectibles.ToList())
                    {
                        CollectibleType type = collectible.CheckCollectCollision(player);
                        if (type != CollectibleType.None)
                        {
                            // Remove the collected collectible
                            Collectible.collectibles.Remove(collectible);

                            // Pass the collected type to the player's attack method
                            player.HandleCollectible(type);

                            // Add a newly found weapon to the UI
                            if (type == CollectibleType.Weapon1)
                            {
                                GUI[2].Enabled = true;
                            }
                            if (type == CollectibleType.Weapon2)
                            {
                                GUI[3].Enabled = true;
                            }
                        }
                    }

                    // Make the camera follow the player
                    camera.Follow(player);

                    // Update the UI buttons
                    foreach (Button button in GUI)
                    {
                        // Update only if enabled
                        if (button.Enabled)
                        {
                            button.Update(gameTime);
                        }
                    }

                    // Once the player runs out of lives, switch the state to game over
                    if (player.Lives <= 0)
                    {
                        currentState = GameState.GameOver;
                    }

                    break;

                // UPDATE THE GAME OVER SCREEN
                case GameState.GameOver:

                    //if player's current score is greater than or equal to the current high score
                    //for easy mode, and the current difficulty is easy, high score saves the new score
                    if (player.Score >= highScore.EasyScore && difficulty.Difficulty == Difficulty.Easy)
                    {
                        highScore.SaveScore(player.Score, highScore.MedScore, highScore.HardScore);
                    }
                    //if player's current score is greater than or equal to the current high score
                    //for medium mode, and the current difficulty is medium, high score saves the new score
                    if (player.Score >= highScore.MedScore && difficulty.Difficulty == Difficulty.Medium)
                    {
                        highScore.SaveScore(highScore.EasyScore, player.Score, highScore.HardScore);
                    }
                    //if player's current score is greater than or equal to the current high score
                    //for hard mode, and the current difficulty is hard, high score saves the new score
                    if (player.Score >= highScore.HardScore && difficulty.Difficulty == Difficulty.Hard)
                    {
                        highScore.SaveScore(highScore.EasyScore, highScore.MedScore, player.Score);
                    }

                    // Connect Game Over to Title Screen
                    if (SingleKeyPress(Keys.Enter, kbState))
                    {
                        currentState = GameState.TitleScreen;
                    }

                    break;

                // UPDATE THE PAUSE MENU
                case GameState.PauseMenu:

                    // Update each button on the pause menu
                    foreach (Button button in pauseMenu)
                    {
                        button.Update(gameTime);
                    }

                    break;

                // UPDATE CONTROLS SCREEN
                case GameState.Instructions:

                    // Update the back button 
                    back.Update(gameTime);

                    break;
            }

            prevKbState = kbState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
           
            // Switch statement based on the currentState variable
            // to determine which screen to draw
            switch (currentState)
            {
                // DRAW TITLE SCREEN
                case GameState.TitleScreen:
                    
                    _spriteBatch.Begin();

                    GraphicsDevice.Clear(Color.Black);

                    // Draw the title screen
                    _spriteBatch.Draw(titleScreen, new Vector2(windowWidth / 2 - titleScreen.Width / 2, windowHeight / 2 - titleScreen.Height / 2), Color.White);
                    
                    _spriteBatch.End();

                    break;

                // DRAW DIFFICULTY SELECTION
                case GameState.DifficultySelect:

                    _spriteBatch.Begin();

                    GraphicsDevice.Clear(Color.Black);

                    // Draw the buttons for difficulty selection
                    foreach (Button button in diffSelect)
                    {
                        button.Draw(_spriteBatch);
                    }

                    _spriteBatch.End();

                    break;

                // DRAW GAMEPLAY
                case GameState.Gameplay:

                    // --- DRAW IN-GAME ELEMENTS ---

                    _spriteBatch.Begin(transformMatrix: camera.Transform);

                    GraphicsDevice.Clear(Color.Black);

                    // Draw tile map
                    tileMap.Draw(_spriteBatch);

                    // Draw player with initial invincibility
                    if ((invincibilityTimer < 10 && invincibilityTimer >= 0) && !(cooldown <= 5 && cooldown > 0))
                    {
                        player.Draw(_spriteBatch, Color.Yellow);
                    }
                    // Draw player cooldown after being hit
                    else if (cooldown <= 5 && cooldown > 0)
                    {
                        player.Draw(_spriteBatch, Color.Black);
                    }
                    // Draw player regularly
                    else
                    {
                        player.Draw(_spriteBatch, Color.Green);
                    }

                    // Draw projectiles
                    player.DrawProjectiles(_spriteBatch);

                    // Drawing enemies
                    foreach (Enemy enemy in enemies)
                    {
                        enemy.Draw(_spriteBatch);
                    }

                    // Drawing collectibles
                    foreach (Collectible collectible in Collectible.collectibles)
                    {
                        if (collectible.Active)
                        {
                            collectible.Draw(_spriteBatch);
                        }
                    }

                    _spriteBatch.End();

                    // --- DRAW THE UI ---

                    _spriteBatch.Begin();

                    // Draw score
                    _spriteBatch.DrawString(uiFont, $"SCORE: {player.Score}", new Vector2(20, windowHeight - 50), Color.White);

                    // Draw god mode statues
                    if (godMode)
                    {
                        _spriteBatch.DrawString(uiFont, $"GOD MODE on", new Vector2(20, 20), Color.White);
                    }
                    else
                    {
                        _spriteBatch.DrawString(uiFont, $"GOD MODE off", new Vector2(20, 20), Color.White);
                    }

                    // Draw the lives
                    for (int i = 0; i < player.Lives; i++)
                    {
                        _spriteBatch.Draw(health, new Vector2(health.Width * 1/2, (windowHeight - health.Height * 3/2) - i * health.Height * 3/2 - 50), Color.Cyan);
                    }

                    // Draw the inventory slots
                    _spriteBatch.DrawString(uiFont, $"CHOOSE YOUR WEAPON", new Vector2(windowWidth / 2 - 194, windowHeight - basicWeapon.Height - 60), Color.White);
                    _spriteBatch.Draw(inventory, new Rectangle(windowWidth / 2 - basicWeapon.Width * 2, windowHeight - basicWeapon.Height - 20, 100, 100), Color.LightGray);
                    _spriteBatch.Draw(inventory, new Rectangle(windowWidth / 2 - basicWeapon.Width / 2, windowHeight - basicWeapon.Height - 20, 100, 100), Color.LightGray);
                    _spriteBatch.Draw(inventory, new Rectangle(windowWidth / 2 - basicWeapon.Width / 2 + basicWeapon.Width * 3 / 2, windowHeight - basicWeapon.Height - 20, 100, 100), Color.LightGray);

                    // Draw the current weapon
                    _spriteBatch.DrawString(uiFont, $"CURRENT", new Vector2(windowWidth - 160 - 20, windowHeight - basicWeapon.Height - 60), Color.White);
                    _spriteBatch.Draw(inventory, new Rectangle(windowWidth - basicWeapon.Width - 20, windowHeight - basicWeapon.Height - 20, 100, 100), Color.LightGray);
                    
                    // Switch through the attack type to determine which sprite to draw for current weapon
                    switch (player.CurrentAttackType)
                    {
                        case AttackType.Basic:
                            _spriteBatch.Draw(basicWeapon, new Rectangle(windowWidth - basicWeapon.Width - 20, windowHeight - basicWeapon.Height - 20, 100, 100), Color.White);
                            break;
                        case AttackType.DoubleDirectional:
                            _spriteBatch.Draw(doubleWeapon, new Rectangle(windowWidth - basicWeapon.Width - 20, windowHeight - basicWeapon.Height - 20, 100, 100), Color.White);
                            break;
                        case AttackType.Shotgun:
                            _spriteBatch.Draw(shotgun, new Rectangle(windowWidth - basicWeapon.Width - 20, windowHeight - basicWeapon.Height - 20, 100, 100), Color.White);
                            break;
                    }

                    // Draw the UI Buttons
                    foreach (Button button in GUI)
                    {
                        if(button.Enabled)
                        {
                            button.Draw(_spriteBatch);
                        }
                    }

                    _spriteBatch.End();

                    break;

                // DRAW GAME OVER SCREEN
                case GameState.GameOver:
                    _spriteBatch.Begin();

                    // Load high scores from a file
                    highScore.LoadScores();

                    GraphicsDevice.Clear(Color.Black);

                    // Diplay the score and a list of highscores for each difficulty
                    _spriteBatch.DrawString(uiFont, "GAME OVER", new Vector2(windowWidth / 2 - 70, windowHeight / 2 - 20), Color.White);
                    _spriteBatch.DrawString(uiFont, $"SCORE: {player.Score}", new Vector2(windowWidth / 2 - 220, windowHeight / 2 + 20), Color.White);
                    _spriteBatch.DrawString(uiFont, $"HIGH SCORE\n" +
                        $"EASY: {highScore.EasyScore}\n" +
                        $"MEDIUM: {highScore.MedScore}\n" +
                        $"HARD: {highScore.HardScore}\n", new Vector2(windowWidth / 2 + 70, windowHeight / 2 + 20), Color.White);
                    _spriteBatch.DrawString(uiFont, "Press 'ENTER' to Exit to Title", new Vector2(windowWidth / 2 - 190, windowHeight / 2 + 220), Color.White);

                    _spriteBatch.End();

                    break;

                // DRAW PAUSE MENU
                case GameState.PauseMenu:

                    _spriteBatch.Begin();

                    GraphicsDevice.Clear(Color.Black);

                    _spriteBatch.DrawString(uiFont, "PAUSED", new Vector2(windowWidth / 2 - 63, 40), Color.White);

                    // Draw buttons in the pause menu
                    foreach (Button button in pauseMenu)
                    {
                        button.Draw(_spriteBatch);
                    }
                    
                    _spriteBatch.End();

                    break;

                // DRAW CONTROLS SCREEN
                case GameState.Instructions:

                    _spriteBatch.Begin();

                    GraphicsDevice.Clear(Color.Black);

                    // Draw instructions text
                    _spriteBatch.DrawString(uiFont, " - use 'WASD' for movement and MOUSE for UI interaction\n" +
                        " - SHOOT and OUTLIVE swarms of enemies\n" +
                        " - GATHER mysterious orbs for health and new weapons\n" +
                        " - once new weapons unlocked, CLICK on a weapon for selection", 
                        new Vector2(windowWidth / 2 - 500, windowHeight / 2 - 30), Color.White);

                    back.Draw(_spriteBatch);

                    _spriteBatch.End();

                    break;

            }

            base.Draw(gameTime);
        }

        /// <summary>
        /// Spawns collectibles 
        /// </summary>
        private void SpawnCollectibles(int collectiblesToSpawn)
        {
            // Spawn collectibles
            for (int i = 0; i < collectiblesToSpawn; i++)
            {
                Collectible.Spawn(windowWidth, windowHeight);
            }
        }

        /// <summary>
        /// Sets the difficulty to easy
        /// </summary>
        private void EasyMode()
        {
            difficulty.Difficulty = Difficulty.Easy;
            currentState = GameState.Gameplay;
        }

        /// <summary>
        /// Sets the difficulty to medium
        /// </summary>
        private void MediumMode()
        {
            difficulty.Difficulty = Difficulty.Medium;
            currentState = GameState.Gameplay;
        }

        /// <summary>
        /// Sets the difficulty to hard
        /// </summary>
        private void HardMode()
        {
            difficulty.Difficulty = Difficulty.Hard;
            currentState = GameState.Gameplay;
        }

        /// <summary>
        /// Switches the weapon to basic
        /// </summary>
        private void SwitchToBasic()
        {
            player.CurrentAttackType = AttackType.Basic;
        }

        /// <summary>
        /// Switches the weapon to double directional, once unlocked
        /// </summary>
        private void SwitchToDouble()
        {
            player.CurrentAttackType = AttackType.DoubleDirectional;
        }

        /// <summary>
        /// Switches the weapon to shotgun, once unlocked
        /// </summary>
        private void SwitchToShotgun()
        {
            player.CurrentAttackType = AttackType.Shotgun;
        }

        /// <summary>
        /// Pauses the game
        /// </summary>
        private void PauseGame()
        {
            currentState = GameState.PauseMenu;
        }

        /// <summary>
        /// Resumes the game from pause menu
        /// </summary>
        private void ResumeGame()
        {
            currentState = GameState.Gameplay;
        }

        /// <summary>
        /// Activates/deactivates God Mode
        /// </summary>
        private void GodMode()
        {
            godMode = !godMode;
        }

        /// <summary>
        /// Displays the instructions and controls for the player
        /// </summary>
        private void Instructions()
        {
            currentState = GameState.Instructions;
        }

        /// <summary>
        /// Goes back from the instructions screen, depending on where in the game it was called
        /// </summary>
        private void BackFromInstructions()
        {
            // If the invincibility timer is less than 2, it means the game has started it,
            // so in this case the instructions screen is called from pause
            if (invincibilityTimer < 2)
            {
                // So go back to pause menu
                PauseGame();
            }
            // Otherwise, it's called from difficulty select
            else
            {
                // So go back to difficulty selection screen
                currentState = GameState.DifficultySelect;
            }
        }

        /// <summary>
        /// Exits to title screen from pause menu
        /// </summary>
        private void ExitToTitle()
        {
            currentState = GameState.TitleScreen;
        }
    }
}