using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Echo
{
    /// <summary>
    /// GameObject child class for the players projectiles
    /// </summary>
    internal class Projectile : GameObject
    {
        // Fields for projectile movement and color
        private Vector2 velocity;
        private float speed = 4f;
        private Color color;


        /// <summary>
        /// Property to store the position of the projectile
        /// </summary>
        public Vector2 Position { get; private set; }


        // Constructor:
        public Projectile(Vector2 position, Vector2 direction)
            : base(null, new Rectangle((int)position.X, (int)position.Y, 6, 6))
        {
            Position = position;
            velocity = direction * speed;
            color = Color.White;
        }


        // Methods:

        /// <summary>
        /// Update method for projectile movement
        /// </summary>
        /// <param name="gameTime"></param>
        public override void Update(GameTime gameTime)
        {
            // Move the projectile
            position.X += (int)velocity.X;
            position.Y += (int)velocity.Y;

            // Update the Position property
            Position = new Vector2(position.X, position.Y);
        }

        /// <summary>
        /// Draw method for drawing the projectile as a simple rectangle
        /// </summary>
        /// <param name="spriteBatch"></param>
        public override void Draw(SpriteBatch spriteBatch)
        {
            // Convert the position (Rectangle) to Vector2
            Vector2 positionVector = new Vector2(position.X, position.Y);
            spriteBatch.Draw(Game1.PixelTexture, positionVector, null, color, 0, Vector2.Zero, new Vector2(4, 4), SpriteEffects.None, 0);
        }
    }
}
