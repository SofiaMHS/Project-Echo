using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Echo
{

    /// <summary>
    /// Enum for collectible type
    /// </summary>
    enum CollectibleType
    {
        None,
        Weapon1,
        Weapon2,
        Health,
    }

    /// <summary>
    /// Inherits from GameObject and holds values and methods for collectibles
    /// </summary>
    internal class Collectible : GameObject
    {
        // Fields:
        private bool active;
        private Rectangle position;

        // List and property to store active collectibles
        public static List<Collectible> collectibles { get; } = new List<Collectible>();

        // Properties:
        public bool Active { get { return active; } set { active = value; } }
        public CollectibleType Type { get; private set; }
        public static Texture2D Texture { get; set; }

        /// <summary>
        /// Parameterized constructor for a Collectible object
        /// that leverages the base parent constructor
        /// </summary>
        /// <param name="texture"></param>
        /// <param name="position"></param>
        /// <param name="active"></param>
        public Collectible(Texture2D texture, Rectangle position, CollectibleType type)
            : base(texture, position)
        {
            active = true;
            Type = type;
            this.position = position;
        }

        // Methods:

        /// <summary>
        /// This method checks for collision between player and a collectible
        /// </summary>
        /// <param name="check"></param>
        /// <returns></returns>
        public CollectibleType CheckCollectCollision(Player player)
        {
            // Checking collision only if the collectible is active
            if (!active)
            { return CollectibleType.None; }

            // Using the Intersects method of the rectangles to check for collision
            if (position.Intersects(player.Position))
            {
                // Deactivating the collectible upon collision
                active = false;
                return Type;
            }
            return CollectibleType.None;
        }

        /// <summary>
        /// Draws active collectible
        /// </summary>
        /// <param name="sb"></param>
        public override void Draw(SpriteBatch spriteBatch)
        {
            // Draw only if the collectible is active
            if (active && Texture != null)
            {
                spriteBatch.Draw(Texture, position, Color.White);
            }
        }

        /// <summary>
        /// Overrides the Update() method in the parent class
        /// but does nothing
        /// </summary>
        /// <param name="gameTime"></param>
        public override void Update(GameTime gameTime) { }

        
        /// <summary>
        /// Method to handle spawning the collectible at a random position
        /// </summary>
        public static void Spawn(int width, int height)
        {
            Random random = new Random();

            // Generate random position within the window bounds
            int randomX = random.Next(0, width);
            int randomY = random.Next(0, height);

            // Determine the collectible type based on the random number
            int randomNumber = random.Next(1, 4);
            CollectibleType type;
            switch (randomNumber)
            {
                case 1:
                    type = CollectibleType.Weapon1;
                    break;
                case 2:
                    type = CollectibleType.Weapon2;
                    break;
                case 3:
                    type = CollectibleType.Health;
                    break;
                default:
                    type = CollectibleType.None;
                    break;
            }

            // Create and add the collectible object to the list
            collectibles.Add(new Collectible(Texture, new Rectangle(randomX, randomY, 30, 30), type));
        }

    }
}
