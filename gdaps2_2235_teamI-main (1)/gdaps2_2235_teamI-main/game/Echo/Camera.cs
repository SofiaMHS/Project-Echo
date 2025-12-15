using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Echo
{
    /// <summary>
    /// Class for player following camera 
    /// </summary>
    internal class Camera
    {

        // Fields for window boarders
        private int windowWidth;
        private int windowHeight;

        // Constrcutor:
        public Camera(int width, int height) 
        {
            this.windowWidth = width;
            this.windowHeight = height;
        }

        /// <summary>
        /// Property for communicating drawing logic
        /// </summary>
        public Matrix Transform { get; private set; }

        /// <summary>
        /// Method for targeting player position via the camera
        /// </summary>
        /// <param name="target"></param>
        public void Follow(Player target)
        {
            //The transform matrix is set to create a new translation using
            //the negative of the targest's x and y, subtracted from the target's 
            //rectangle width and height divided by 2. This value is then multiplied
            //by another translation matrix created from the widow's width and height
            //divided by two
            Transform = Matrix.CreateTranslation(
                -target.Position.X - (target.Position.Width / 2),
                -target.Position.Y - (target.Position.Height / 2),
                0) * Matrix.CreateTranslation(windowWidth / 2, windowHeight / 2, 0);
        }
    }
}
