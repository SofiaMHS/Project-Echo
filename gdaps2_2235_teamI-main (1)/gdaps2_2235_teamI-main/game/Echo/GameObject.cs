using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Echo
{
    public abstract class GameObject
    {
        // Fields
        protected Texture2D asset;
        protected Rectangle position;

        /// <summary>
        /// Gets the position of the game object
        /// </summary>
        public Rectangle Position { get { return position; } }

        /// <summary>
        /// Parameterized constructor for a game object that takes in
        /// the asset texture and its position
        /// </summary>
        /// <param name="asset"></param>
        /// <param name="position"></param>
        protected GameObject(Texture2D asset, Rectangle position)
        {
            this.asset = asset;
            this.position = position;
        }

        protected GameObject()
        {

        }

        protected GameObject(Texture2D asset)
        {
            this.asset = asset;
        }


        /// <summary>
        /// Uses the SpriteBatch object to draw itself
        /// </summary>
        /// <param name="spriteBatch"></param>
        public virtual void Draw(SpriteBatch spriteBatch)
        {

            spriteBatch.Draw(asset, position, Color.White);
        }

        /// <summary>
        /// Uses the SpriteBatch object to draw itself with a custom color
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="color"></param>
        public virtual void Draw(SpriteBatch spriteBatch, Color color)
 
        {

            spriteBatch.Draw(asset, position, color);
        }

        /// <summary>
        /// Implemented by child classes so that they can 
        /// update themselves as needed for the current frame
        /// </summary>
        /// <param name="gameTime"></param>
        public abstract void Update(GameTime gameTime);
    }
}
