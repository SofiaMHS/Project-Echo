using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echo
{
    /// <summary>
    /// Player state enum
    /// </summary>
    enum PlayerState
    {
        FaceNorth,
        WalkNorth,
        FaceWest,
        WalkWest,
        FaceSouth,
        WalkSouth,
        FaceEast,
        WalkEast,
    }

    /// <summary>
    /// Player attack enum
    /// </summary>
    public enum AttackType
    {
        Basic,              // None
        DoubleDirectional,  // Weapon1
        Shotgun             // Weapon2
    }

    /// <summary>
    /// Player child class which inherits from GameObject parent class
    /// </summary>
    internal class Player : GameObject
    {
        // Class specific fields for the player
        private PlayerState state;
        public AttackType CurrentType;
        private Texture2D spriteSheet;
        private Rectangle position;
        private Vector2 positionForAnim;
        private int windowHeight;
        private int windowWidth;

        private int lives;
        private bool isAlive = true;
        private bool isArmed;

        private int score;
        private int collectibleCount;

        // List to store projectiles and speed of shooting fields
        private List<Projectile> projectiles;
        private double shootTimer = 0;
        private double shootInterval = 0.2; // Interval between auto-attacks

        // Animation fields
        private int frame;              
        private double timeCounter;
        private double fps;
        private double timePerFrame;

        // Constants for "source" rectangle (inside the player spritesheet)
        const int WalkFrameCount = 3;       // The number of frames in the animation
        const int SpriteRectOffsetY = 128;   // How far down in the image are the frames?
        const int SpriteRectHeight = 128;     // The height of a single frame
        const int SpriteRectWidth = 128;      // The width of a single frame

        // Properties
        public Rectangle Position { get { return new Rectangle((int)positionForAnim.X + 48, (int)positionForAnim.Y + 38, 32, 52); } }
        public int Lives { get { return lives; } set { lives = value; } }
        public bool IsAlive { get { return isAlive; } set { isAlive = value; } }
        public bool IsArmed { get { return isArmed; } set { isArmed = value; } }
        public AttackType CurrentAttackType { get; set; } = AttackType.Basic;

        /// <summary>
        /// Property for the level score, which returns
        /// the score and sets to score to a value
        /// </summary>
        public int Score
        {
            get { return score; }
            set { score = value; }
        }

        /// <summary>
        /// Parameterized constructor for the player which bases on the GameObject constructor
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="position"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Player(Texture2D asset, Rectangle position, int width, int height, PlayerState startingState)
            : base(asset, position)
        {
            // Initialize general variables for the player
            spriteSheet = asset;
            this.position = position;
            positionForAnim.X = position.X;
            positionForAnim.Y = position.Y;
            windowHeight = height;
            windowWidth = width;
            state = startingState;

            // Initialize variables for score managing
            score = 0;

            // Initialize variables for movement animation
            fps = 10.0;
            timePerFrame = 1.0 / fps;

            // Initialize the list of projectiles
            projectiles = new List<Projectile>();

            this.lives = 3; 
        }

        /// <summary>
        /// Update method for the player class which overrides the base 
        /// Game Object class Update method
        /// </summary>
        /// <param name="gameTime"></param>
        public override void Update(GameTime gameTime)
        {
            //local variables to get the current keyboardstate
            KeyboardState kybrdState = Keyboard.GetState();

            switch (state)
            {
                // In case of facing up
                case PlayerState.FaceNorth:
                    // If W key pressed, walk up
                    if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.WalkNorth;
                    }
                    // If A key pressed, face left
                    else if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If S key pressed, face down
                    else if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    // If D key pressed, face right
                    else if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;

                // In case of facing left
                case PlayerState.FaceWest:
                    // If A key pressed, walk left
                    if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.WalkWest;
                    }
                    // If W key pressed, face up
                    else if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If S key pressed, face down
                    else if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    // If D key pressed, face right
                    else if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;

                // In case of facing down
                case PlayerState.FaceSouth:
                    // If S key pressed, walk down
                    if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.WalkSouth;
                    }
                    // If W key pressed, face up
                    else if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If A key pressed, face left
                    else if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If D key pressed, face right
                    else if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;

                // In case of facing right
                case PlayerState.FaceEast:
                    // If D key pressed, walk right
                    if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.WalkEast;
                    }
                    // If W key pressed, face up
                    else if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If D key pressed, face left
                    else if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If S key pressed, face down
                    else if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    break;

                // In case of walking up
                case PlayerState.WalkNorth:
                    // If W key pressed, walk left
                    if (kybrdState.IsKeyDown(Keys.W) && positionForAnim.Y > 0)
                    {
                        positionForAnim.Y -= 5;
                    }
                    // If W key released, face up
                    else if (kybrdState.IsKeyUp(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If A key pressed, face left
                    else if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If S key pressed, face down
                    else if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    // If D key pressed, face right
                    else if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;

                // In case of walking left
                case PlayerState.WalkWest:
                    // If A key pressed, walk left
                    if (kybrdState.IsKeyDown(Keys.A) && positionForAnim.X > 0)
                    {
                        positionForAnim.X -= 5;
                    }
                    // If W key pressed, face up
                    else if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If A key released, face left
                    else if (kybrdState.IsKeyUp(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If S key pressed, face down
                    else if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    // If D key pressed, face right
                    else if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;

                // In case of walking down
                case PlayerState.WalkSouth:
                    // If S key pressed, walk down
                    if (kybrdState.IsKeyDown(Keys.S) && positionForAnim.Y < windowHeight)
                    {
                        positionForAnim.Y += 5;
                    }
                    // If W key pressed, face up
                    else if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If A key pressed, face left
                    else if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If S key released, face down
                    else if (kybrdState.IsKeyUp(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    // If D key pressed, face right
                    else if (kybrdState.IsKeyDown(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;

                // In case of walking right
                case PlayerState.WalkEast:
                    // If D key pressed, walk right
                    if (kybrdState.IsKeyDown(Keys.D) && positionForAnim.X < windowWidth)
                    {
                        positionForAnim.X += 5;
                    }
                    // If W key pressed, face up
                    else if (kybrdState.IsKeyDown(Keys.W))
                    {
                        state = PlayerState.FaceNorth;
                    }
                    // If A key pressed, face left
                    else if (kybrdState.IsKeyDown(Keys.A))
                    {
                        state = PlayerState.FaceWest;
                    }
                    // If S key pressed, face down
                    else if (kybrdState.IsKeyDown(Keys.S))
                    {
                        state = PlayerState.FaceSouth;
                    }
                    // If D key released, face right
                    else if (kybrdState.IsKeyUp(Keys.D))
                    {
                        state = PlayerState.FaceEast;
                    }
                    break;
            }


            // Auto Attcking logic
            if (isAlive)
            {
                // Updating attack invincibilityTimer and triggering shooting
                shootTimer += gameTime.ElapsedGameTime.TotalSeconds;
                if (shootTimer >= shootInterval)
                {
                    Attack();
                    shootTimer = 0;
                }

                // Update player animation
                UpdateAnimation(gameTime);
            }

            // Update projectiles
            foreach (Projectile projectile in projectiles.ToList())
            {
                projectile.Update(gameTime);

                // Remove projectiles that are off-screen
                if (!IsProjectileWithinBounds(projectile))
                    projectiles.Remove(projectile);
            }
        }

        /// <summary>
        /// Updates player's animation as necessary
        /// </summary>
        /// <param name="gameTime">Time information</param>
        public void UpdateAnimation(GameTime gameTime)
        {
            // How much time has passed?  
            timeCounter += gameTime.ElapsedGameTime.TotalSeconds;

            // If enough time has passed:
            if (timeCounter >= timePerFrame)
            {
                // Adjust the frame to the next image
                frame += 1;

                // If the end of walk cycle has been reached
                if (frame > WalkFrameCount)
                {
                    // Back to the first frame in the walk cycle
                    frame = 0;
                }

                timeCounter -= timePerFrame;    // Remove the time we "used" - don't reset to 0
                                                // This keeps the time passed 
            }
        }

        /// <summary>
        /// Draws the player onto the given sprite batch based on his current state (and
        /// the current frame in the animation)
        /// </summary>
        /// <param name="spriteBatch"></param>
        public override void Draw(SpriteBatch spriteBatch, Color color)
        {
            switch (state)
            {
                case PlayerState.FaceNorth:
                    DrawStandingNorth(spriteBatch, color);
                    break;
                case PlayerState.FaceWest:
                    DrawStandingEast(spriteBatch, color, SpriteEffects.FlipHorizontally);
                    break;
                case PlayerState.FaceSouth:
                    DrawStandingSouth(spriteBatch, color);
                    break;
                case PlayerState.FaceEast:
                    DrawStandingEast(spriteBatch, color, SpriteEffects.None);
                    break;
                case PlayerState.WalkNorth:
                    DrawWalkingNorth(spriteBatch, color);
                    break;
                case PlayerState.WalkWest:
                    DrawWalkingEast(spriteBatch, color, SpriteEffects.FlipHorizontally);
                    break;
                case PlayerState.WalkSouth:
                    DrawWalkingSouth(spriteBatch, color);
                    break;
                case PlayerState.WalkEast:
                    DrawWalkingEast(spriteBatch, color, SpriteEffects.None);
                    break;

            }
        }

        /// <summary>
        /// Draws only the left-most frame of the player in the third row, 
        /// which is him standing and facing up
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        private void DrawStandingNorth(SpriteBatch spriteBatch, Color color)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    0,                          //   - This rectangle specifies
                    SpriteRectOffsetY * 2,       //	   where "inside" the texture
                    SpriteRectWidth,             //     to get pixels (We don't want to
                    SpriteRectHeight),           //     draw the whole thing)
                color,                          // - The color
                0,                              // - Rotation (none currently)
                Vector2.Zero,                   // - Origin inside the image (top left)
                1.0f,                           // - Scale (100% - no change)
                SpriteEffects.None,             // - Can be used to flip the image
                0);                             // - Layer depth (unused)

        }

        /// <summary>
        /// Draws only the left-most frame of the player in the second row, 
        /// which is him standing and facing right
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        /// <param name="flipSprite">
        /// Enum values for flipping the sprite horizontally
        /// and or vertically
        /// </param>
        private void DrawStandingEast(SpriteBatch spriteBatch, Color color, SpriteEffects flipSprite)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    0,                          //   - This rectangle specifies
                    SpriteRectOffsetY,           //	   where "inside" the texture
                    SpriteRectWidth,             //     to get pixels (We don't want to
                    SpriteRectHeight),           //     draw the whole thing)
                color,                          // - The color
                0,                              // - Rotation (none currently)
                Vector2.Zero,                   // - Origin inside the image (top left)
                1.0f,                           // - Scale (100% - no change)
                flipSprite,                     // - Can be used to flip the image
                0);                             // - Layer depth (unused)

        

        }

        /// <summary>
        /// Draws only the left-most frame of the player in the first row, 
        /// which is him standing and facing down
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        private void DrawStandingSouth(SpriteBatch spriteBatch, Color color)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    0,                          //   - This rectangle specifies
                    0,                           //	   where "inside" the texture
                    SpriteRectWidth,             //     to get pixels (We don't want to
                    SpriteRectHeight),           //     draw the whole thing)
                color,                          // - The color
                0,                              // - Rotation (none currently)
                Vector2.Zero,                   // - Origin inside the image (top left)
                1.0f,                           // - Scale (100% - no change)
                SpriteEffects.None,             // - Can be used to flip the image
                0);                             // - Layer depth (unused)

          
        }

        /// <summary>
        /// Draws the player running upward, based on the current FRAME field in the sixth row
        /// which is changed by the code in UpdateAnimation
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        private void DrawWalkingNorth(SpriteBatch spriteBatch, Color color)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    frame * SpriteRectWidth,     //   - This rectangle specifies
                    SpriteRectOffsetY * 5,       //	   where "inside" the texture
                    SpriteRectWidth,             //     to get pixels (We don't want to
                    SpriteRectHeight),           //     draw the whole thing)
                color,                          // - The color
                0,                              // - Rotation (none currently)
                Vector2.Zero,                   // - Origin inside the image (top left)
                1.0f,                           // - Scale (100% - no change)
                SpriteEffects.None,             // - Can be used to flip the image
                0);                             // - Layer depth (unused)

           
        }

        /// <summary>
        /// Draws the player running to the right, based on the current FRAME field in the fifth row
        /// which is changed by the code in UpdateAnimation
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        /// <param name="flipSprite">
        /// Enum values for flipping the sprite horizontally
        /// and or vertically
        /// </param>
        private void DrawWalkingEast(SpriteBatch spriteBatch, Color color, SpriteEffects flipSprite)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    frame * SpriteRectWidth,     //   - This rectangle specifies
                    SpriteRectOffsetY * 4,       //	   where "inside" the texture
                    SpriteRectWidth,             //     to get pixels (We don't want to
                    SpriteRectHeight),           //     draw the whole thing)
                color,                          // - The color
                0,                              // - Rotation (none currently)
                Vector2.Zero,                   // - Origin inside the image (top left)
                1.0f,                           // - Scale (100% - no change)
                flipSprite,                     // - Can be used to flip the image
                0);                             // - Layer depth (unused)

           
        }

        /// <summary>
        /// Draws the player running downward, based on the current FRAME field in the fourth row
        /// which is changed by the code in UpdateAnimation
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        private void DrawWalkingSouth(SpriteBatch spriteBatch, Color color)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    frame * SpriteRectWidth,     //   - This rectangle specifies
                    SpriteRectOffsetY * 3,       //	   where "inside" the texture
                    SpriteRectWidth,             //     to get pixels (We don't want to
                    SpriteRectHeight),           //     draw the whole thing)
                color,                          // - The color
                0,                              // - Rotation (none currently)
                Vector2.Zero,                   // - Origin inside the image (top left)
                1.0f,                           // - Scale (100% - no change)
                SpriteEffects.None,             // - Can be used to flip the image
                0);                             // - Layer depth (unused)

         
        }

        /// <summary>
        /// Method to center image in the screen
        /// </summary>
        public void Center()
        {
            positionForAnim.X = windowWidth / 2 - SpriteRectWidth / 2;
            positionForAnim.Y = windowHeight / 2 - SpriteRectHeight / 2;
        }


        /// <summary>
        /// Attack method for the player to fire projectiles
        /// </summary>
        public void Attack()
        {
            // Getting the direction the player is facing
            Vector2 direction = Vector2.Zero;
            switch (state)
            {
                case PlayerState.FaceNorth:
                    direction.Y = -1;
                    break;
                case PlayerState.FaceWest:
                    direction.X = -1;
                    break;
                case PlayerState.FaceSouth:
                    direction.Y = 1;
                    break;
                case PlayerState.FaceEast:
                    direction.X = 1;
                    break;
                case PlayerState.WalkNorth:
                    direction.Y = -1;
                    break;
                case PlayerState.WalkWest:
                    direction.X = -1;
                    break;
                case PlayerState.WalkSouth:
                    direction.Y = 1;
                    break;
                case PlayerState.WalkEast:
                    direction.X = 1;
                    break;
            }

            // Calculating the velocity of projectile based on the direction and desired speed
            Vector2 velocity = Vector2.Normalize(direction) * 2f;

            // Creating a new projectile and adding it to the list
            Vector2 projectilePosition = new Vector2(Position.X + Position.Width / 2, Position.Y + Position.Height / 2);
            Projectile projectile = new Projectile(projectilePosition, velocity);
            projectiles.Add(projectile);

            // If current attack type is DoubleDirectional, also shoot in the opposite direction
            if (CurrentAttackType == AttackType.DoubleDirectional)
            {
                // Calculating opposite direction
                Vector2 oppositeDirection = -direction;

                // Create a projectile in the opposite direction
                Projectile oppositeProjectile = new Projectile(projectilePosition, Vector2.Normalize(oppositeDirection) * 2f);
                projectiles.Add(oppositeProjectile);
            }

            // If the current attack type is Shotgun and the collectible is Weapon2
            if (CurrentAttackType == AttackType.Shotgun)
            {
                // Calculate the velocities of the diagonal projectiles (in x and y directions)
                Vector2 xDV = Vector2.Normalize(new Vector2(direction.X, -0.2f)) * 2f; // Slight upward angle
                Vector2 xRDV = Vector2.Normalize(new Vector2(direction.X, 0.2f)) * 2f; // Slight downward angle
                Vector2 yDV = Vector2.Normalize(new Vector2(-0.2f, direction.Y)) * 2f; // Slight upward angle
                Vector2 yRDV = Vector2.Normalize(new Vector2(0.2f, direction.Y)) * 2f; // Slight downward angle

                Projectile xDiagonalVelocity = new Projectile(projectilePosition, Vector2.Normalize(xDV) * 2f);
                Projectile xReverseDiagonalVelocity = new Projectile(projectilePosition, Vector2.Normalize(xRDV) * 2f);
                Projectile yDiagonalVelocity = new Projectile(projectilePosition, Vector2.Normalize(yDV) * 2f);
                Projectile yReverseDiagonalVelocity = new Projectile(projectilePosition, Vector2.Normalize(yRDV) * 2f);

                // Add the diagonal projectiles (in x and y directions)
                projectiles.Add(xDiagonalVelocity);
                projectiles.Add(xReverseDiagonalVelocity);
                projectiles.Add(yDiagonalVelocity);
                projectiles.Add(yReverseDiagonalVelocity);
            }
        }

        /// <summary>
        /// Draw method to draw projectiles
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void DrawProjectiles(SpriteBatch spriteBatch)
        {
            foreach (Projectile projectile in projectiles)
            {
                projectile.Draw(spriteBatch);
            }
        }

        /// <summary>
        /// Checking if a projectile is within the game bounds
        /// </summary>
        /// <param name="projectile"></param>
        /// <returns></returns>
        private bool IsProjectileWithinBounds(Projectile projectile)
        {
            Rectangle screenBounds = new Rectangle(0, 0, windowWidth, windowHeight);
            return screenBounds.Contains(projectile.Position);
        }

        /// <summary>
        /// Method to get the list of projectiles
        /// </summary>
        /// <returns></returns>
        public List<Projectile> GetProjectiles()
        {
            return projectiles;
        }

        /// <summary>
        /// Handles the results of collection
        /// </summary>
        /// <param name="collectibleType"></param>
        public void HandleCollectible(CollectibleType collectibleType)
        {
            switch (collectibleType)
            {
                case CollectibleType.Weapon1:
                    CurrentAttackType = AttackType.DoubleDirectional;
                    break;
                case CollectibleType.Weapon2:
                    CurrentAttackType = AttackType.Shotgun;
                    break;
                case CollectibleType.Health:
                    lives++;
                    break;
                default:
                    // Default attack otherwise
                    break;
            }
        }

    }
}
