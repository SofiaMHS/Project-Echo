using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echo
{
    public delegate void OnButtonClickDelegate();

    public class Button
    {
        // Fields
        protected SpriteFont font;
        protected MouseState prevMState;
        protected bool enabled;
        private string text;
        protected Rectangle position; 
        private Vector2 textLoc;
        Texture2D buttonImg;
        private Color textColor;

        public bool Enabled { get { return enabled; } set { enabled = value; } }
        
        // Events
        public event OnButtonClickDelegate OnLeftButtonClick;
        public event OnButtonClickDelegate OnRightButtonClick;

        /// <summary>
        /// +
        /// </summary>
        /// <param name="device"></param>
        /// <param name="position"></param>
        /// <param name="text"></param>
        /// <param name="font"></param>
        /// <param name="color"></param>
        public Button(GraphicsDevice device, Rectangle position, String text, SpriteFont font, Color textColor, Texture2D buttonImg, Color color, bool enabled)
        {
            // Save copies/references to the info we'll need later
            this.font = font;
            this.position = position;
            this.text = text;
            this.textColor = textColor;
            this.enabled = enabled;

            // Figure out where on the button to draw it
            Vector2 textSize = font.MeasureString(text);
            textLoc = new Vector2(
                (position.X + position.Width / 2) - textSize.X / 2,
                (position.Y + position.Height / 2) - textSize.Y / 2
            );

            // Handling custom textures for buttons
            if (buttonImg != null)
            {
                this.buttonImg = buttonImg;
            }
            else
            {
                this.buttonImg = new Texture2D(device, position.Width, position.Height, false, SurfaceFormat.Color);
                int[] colorData = new int[this.buttonImg.Width * this.buttonImg.Height];
                Array.Fill<int>(colorData, (int)color.PackedValue);
                this.buttonImg.SetData<Int32>(colorData, 0, colorData.Length);
            }
        }

        /// <summary>
        /// Update the button based on mouse clicks
        /// </summary>
        /// <param name="gameTime"></param>
        public void Update(GameTime gameTime)
        {
            // Check/capture the mouse state regardless of whether this button
            // if active so that it's up to date next time!
            MouseState mState = Mouse.GetState();
            if (mState.LeftButton == ButtonState.Released &&
                prevMState.LeftButton == ButtonState.Pressed &&
                this.position.Contains(mState.Position))
            {
                if (OnLeftButtonClick != null)
                {
                    OnLeftButtonClick();
                }
            }

            // Check right button click
            if (mState.RightButton == ButtonState.Released &&
                prevMState.RightButton == ButtonState.Pressed &&
                this.position.Contains(mState.Position))
            {
                if (OnRightButtonClick != null)
                {
                    OnRightButtonClick();
                }
            }

            prevMState = mState;
        }

        /// <summary>
        /// Draw the button
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void Draw(SpriteBatch spriteBatch)
        {
            if (Enabled)
            {
                // Draw the button itself
                spriteBatch.Draw(buttonImg, position, Color.White);

                // Draw button text over the button
                spriteBatch.DrawString(font, text, textLoc, textColor);
            }
        }
    }
}
