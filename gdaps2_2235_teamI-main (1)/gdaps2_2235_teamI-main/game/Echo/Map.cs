using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Echo
{
    internal class Map
    {
        //fields for Map, including the 
        //window width and height, a random object
        private int windowWidth;
        private int windowHeight;
        private Random rng;

        //fields cont. for Map, list of tile textures,
        //and a 2D array of points
        private List<Texture2D> tiles;
        private Point[,] tilesPoints;

        /// <summary>
        /// Constructor for Map, uses width and height for
        /// game
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Map(int width, int height)
        {
            //rng is set to a new random object
            rng = new Random();
            //window width and height are set
            this.windowHeight = height;
            this.windowWidth = width;

            //tiles list is set to new empty list
            tiles = new List<Texture2D>();

            //tile points is set to a new array with width/120 rows
            //and height/120 columns
            tilesPoints = new Point[width / 120, height / 120];

            //for loop to go through and fill the array
            for (int i = 0; i < width / 120; i++)
            {
                for (int j = 0; j < height / 120; j++)
                {
                    //if we are at the top of the array, the points are
                    //filled out by multiplying the value of j by 120
                    if (i == 0)
                    {
                        tilesPoints[i, j] = new Point(0, j * 120);
                    }
                    //if we are at the leftmost side of the array, the points
                    //are filled out by multiplying the value of i by 120
                    if (j == 0)
                    {
                        tilesPoints[i, j] = new Point(i * 120, 0);
                    }
                    //if we are anywhere else in the array, both i and 
                    //j are multiplyed by 120
                    if (0 < i && i < width)
                    {
                        tilesPoints[i, j] = new Point(i * 120, j * 120);
                    }
                }
            }

        }

        /// <summary>
        /// Method to add a tile texture to the tiles
        /// array
        /// </summary>
        /// <param name="tile"></param>
        public void AddTile(Texture2D tile)
        {
            tiles.Add(tile);
        }

        /// <summary>
        /// Method to draw the tile map
        /// </summary>
        /// <param name="sb"></param>
        public void Draw(SpriteBatch sb)
        {
            //foreach loop to go through the array
            //of points
            foreach (Point p in tilesPoints)
            {
                //integer to get a random index in tiles list
                int randInt = rng.Next(0, tiles.Count);

                //random tile from the tile list is drawn at the current point
                sb.Draw(tiles[randInt], new Vector2(p.X, p.Y), Color.White);
            }
        }

    }
}
