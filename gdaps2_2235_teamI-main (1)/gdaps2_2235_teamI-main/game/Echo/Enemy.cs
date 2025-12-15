using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Echo
{
    public enum EnemyType
    {
        Speedster,
        Vanilla,
        Tank
    }

    enum EnemyState
    {
        WalkWest,
        WalkEast,
        DieWest,
        DieEast,
    }

    /// <summary>
    /// 
    /// </summary>
    internal class Enemy : GameObject
    {
        // Fields: 
        private EnemyType type;
        private EnemyState state;
        private Texture2D spriteSheet;
        private Vector2 positionForAnim;
        private int frame;
        private double timeCounter;
        private double fps;
        private double timePerFrame;

        const int WalkFrameCount = 3;
        const int SpriteRectOffsetY = 128;
        const int SpriteRectHeight = 128;
        const int SpriteRectWidth = 128;

        private bool isAlive;
        private int windowWidth;
        private int windowHeight;

        Vector2 direction;
        private Player player;

        private double timer;
        private double randomDouble;

        // Type-specific variables
        private Color color;
        private float speed;
        private int strength;
        private List<double> chancesToSpawn;


        // Properties:

        public bool IsAlive { get { return isAlive; } set { isAlive = value; } }
        public Rectangle Position { get { return new Rectangle((int)positionForAnim.X + 48, (int)positionForAnim.Y + 38, 32, 52); } }
        public EnemyState State { get { return state; } set { state = value; } }
        public EnemyType Type { get { return type; } set { type = value; } }
        public Color Color { get { return color; } set { color = value; } }
        public float Speed { get { return speed; } set { speed = value; } }
        public int Strength { get { return strength; } set { strength = value; } }

        /// <summary>
        /// Constructor for the enemy, which utilizes the
        /// base class constructor for the asset and position 
        /// variables. Window width and height are stored in the class
        /// specific fields for the enemy. 
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="position"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Enemy(Texture2D asset, Vector2 position, int width, int height, EnemyState startingState, Player player, List<double> chances)
            : base(asset)
        {
            this.windowHeight = height;
            this.windowWidth = width;
            spriteSheet = asset;
            positionForAnim = position;
            state = startingState;
            this.player = player;
            chancesToSpawn = chances;
            this.isAlive = true;

            fps = 10.0;
            timePerFrame = 1.0 / fps;

            timer = 10;

            // Generate a random value between 0.0 and 1.0
            randomDouble = new Random().NextDouble();

            // Chance for Speedster to spawn
            if (randomDouble < chancesToSpawn[0])
            {
                type = EnemyType.Speedster;
                color = Color.HotPink;
                speed = 3.7f;
                strength = 1;
            }
            // Chance for Vanilla to spawn
            else if (randomDouble < chancesToSpawn[1])
            {
                type = EnemyType.Vanilla;
                color = Color.Red;
                speed = 2.5f;
                strength = 1;
            }
            // Chance for Tank to spawn
            else if (randomDouble < chancesToSpawn[2])
            {
                type = EnemyType.Tank;
                color = Color.DimGray;
                speed = 1.3f;
                strength = 3;
            }
            // Vanilla by default
            else
            {
                type = EnemyType.Vanilla;
                color = Color.Red;
                speed = 2.5f;
                strength = 1;
            }
        }

        /// <summary>
        /// Update method for the enemy which allows it to move 
        /// horizontally at a speed of 2 x units, and wrap around the
        /// screen if the enemy goes out of bounds
        /// </summary>
        /// <param name="gameTime"></param>
        public override void Update(GameTime gameTime)
        {

            // Calculate the direction vector towards the player
            direction = Vector2.Normalize(player.Position.Center.ToVector2() 
                - (Position.Location.ToVector2() + new Vector2(Position.Width/2, Position.Height/2)));
            
            if (Position != player.Position)
            {
                // Move the enemy towards the player
                positionForAnim += direction * speed;
            }

            // Handle correct animation for the direction
            if (direction.X < 0)
            {
                state = EnemyState.WalkWest;
            }
            else
            {
                state = EnemyState.WalkEast;
            }

        }

        /// <summary>
        /// Updates enemy's walk animation as necessary
        /// </summary>
        /// <param name="gameTime">Time information</param>
        public void UpdateWalkAnimation(GameTime gameTime)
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
        /// Updates enemy's death animation as necessary
        /// </summary>
        /// <param name="gameTime">Time information</param>
        public void UpdateDeathAnimation(GameTime gameTime)
        {
            // How much time has passed?  
            timeCounter += gameTime.ElapsedGameTime.TotalSeconds;

            // If enough time has passed:
            if (timeCounter >= timePerFrame)
            {
                // Adjust the frame to the next image
                frame += 1;

                // If the end of walk cycle has been reached
                if (frame > 2)
                {
                    // Back to the first frame in the walk cycle
                    frame = 0;
                }

                timeCounter -= timePerFrame;    // Remove the time we "used" - don't reset to 0
                                                // This keeps the time passed 
            }
        }

        /// <summary>
        /// Method to draw the enemy sprite based on its
        /// current state
        /// </summary>
        /// <param name="sb"></param>
        public override void Draw(SpriteBatch sb)
        {
            switch (state)
            {
                //if the enemy's state is walking west, the method to draw walking
                //east will be called and will be flipped 
                case EnemyState.WalkWest:
                    DrawWalkingEast(sb, color, SpriteEffects.FlipHorizontally);
                    break;
                //if the enemy's state is walking east, the method to draw walking
                //east will be called
                case EnemyState.WalkEast:
                    DrawWalkingEast(sb, color, SpriteEffects.None);
                    break;
                //if the enemy's state is die west, the method to draw the die
                //animation in the east direction will be called and will be flipped 
                case EnemyState.DieWest:
                    DrawDyingEast(sb, color, SpriteEffects.None);
                    break;
                //if the enemy's state is die west, the method to draw the die
                //animation in the east direction will be called
                case EnemyState.DieEast:
                    DrawDyingEast(sb, color, SpriteEffects.FlipHorizontally);
                    break;
            }
        }

        /// <summary>
        /// Draws the player running to the right, based on the current FRAME field in the fifth row
        /// which is changed by the code in UpdateAnimation
        /// </summary>
        /// <param name="flipSprite">
        /// Enum values for flipping the sprite horizontally
        /// and or vertically
        /// </param>
        private void DrawWalkingEast(SpriteBatch spriteBatch, Color color, SpriteEffects flipSprite)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                       // - The location to draw on the screen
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
        /// Draws the enemy dying while facing east, based on the current FRAME field in the 8th and 11th rows
        /// which is changed by the code in UpdateAnimation
        /// </summary>
        /// <param name="flipSprite">
        /// Enum values for flipping the sprite horizontally
        /// and or vertically
        /// </param>
        private void DrawDyingEast(SpriteBatch spriteBatch, Color color, SpriteEffects flipSprite)
        {
            spriteBatch.Draw(
                spriteSheet,                    // - The texture to draw
                positionForAnim,                // - The location to draw on the screen
                new Rectangle(                  // - The "source" rectangle
                    frame * SpriteRectWidth,    //   - This rectangle specifies
                    SpriteRectOffsetY * 9,       //	   where "inside" the texture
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
        /// Method to check if the Enemy object has
        /// contacted another Game Object object. 
        /// </summary>
        /// <param name="check"></param>
        /// <returns></returns>
        public bool CheckCollision(Player check)
        {
            
            //if the Enemy has collided with the checked object,
            //the method returns true
            if (this.Position.Intersects(check.Position))
            {
                return true;
            }
            //in all other cases method returns false
            return false;

        }

        /// <summary>
        /// Method to check if the enemy object has collided with a projectile.
        /// </summary>
        /// <param name="check"></param>
        /// <returns></returns>
        public bool CheckProjectileCollision(Projectile projectile)
        {
            // If the Enemy collids with the projectile object, return true
            if (this.Position.Intersects(new Rectangle((int)projectile.Position.X, (int)projectile.Position.Y, 4, 4)))
            {
                this.IsAlive = false;
                return true;
            }
            // If not, return false
            return false;
        }
    }
}
