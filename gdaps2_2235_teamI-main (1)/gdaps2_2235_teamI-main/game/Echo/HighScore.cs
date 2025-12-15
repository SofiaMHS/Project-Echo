using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Echo
{
    enum GameState
    {
        TitleScreen,
        Gameplay,
        PauseMenu,
        Controls,
        GameOver
    }

    internal class HighScore
    {
        //fields for high score
        private int easyScore;
        private int medScore;
        private int hardScore;
        private string fileName;
        

        /// <summary>
        /// Constructor for high score, which sets up the name
        /// for the file to save scores in
        /// </summary>
        public HighScore()
        {
            easyScore = 0;
            medScore = 0;
            hardScore = 0;
            fileName = "../../../highScore.txt";
        }

        /// <summary>
        /// Get/set property for easy score
        /// </summary>
        public int EasyScore
        {
            get { return easyScore; }
            set { this.easyScore = value; }
        }

        /// <summary>
        /// Get/set property for medium score
        /// </summary>
        public int MedScore
        {
            get { return medScore; }
            set { this.medScore = value; }
        }

        /// <summary>
        /// Get/set property for hard score
        /// </summary>
        public int HardScore
        {
            get { return hardScore; }
            set { this.hardScore = value; }
        }

        /// <summary>
        /// Method to save the high scores for each game mode
        /// </summary>
        /// <param name="newEasyScore"></param>
        /// <param name="newMedScore"></param>
        /// <param name="newHardScore"></param>
        public void SaveScore(int newEasyScore, int newMedScore, int newHardScore)
        {
            //stream writer is opened and set to null
            StreamWriter writer = null;

            //try/catch to save the scores
            try
            {
                //writer is set to a new stream writer using filename
                writer = new StreamWriter(fileName);

                //the parameters representing the new scores are written into the file
                writer.Write("{0}|{1}|{2}", newEasyScore, newMedScore, newHardScore);

            }
            //catch for generic exception e
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            //if statement to close the writer once finished
            if(writer != null)
            {
                writer.Close();
            }
            
        }

        /// <summary>
        /// Method to load the scores from the save file
        /// </summary>
        public void LoadScores()
        {
            //as long as the file isn't null
            if(fileName != null)
            {
                //stream reader reader is created
                StreamReader reader = null;

                //string line is declared and initialized to null
                string line = null; 

                //try/catch for loading the file
                try
                {
                    //reader is set to a new stream reader from the filename
                    reader = new StreamReader(fileName);

                    //while the line being read isn't null
                    while((line = reader.ReadLine()) != null)
                    {
                        //array to split the data in line by |
                        string[] data = line.Split('|');

                        //scores are set to their corresponding 
                        //values in the data array
                        easyScore = int.Parse(data[0]);
                        medScore = int.Parse(data[1]);
                        hardScore = int.Parse(data[2]);
                    }

                }
                //generic catch for load
                catch (Exception e) 
                { 
                    Console.WriteLine(e.ToString());
                }
                //once reader is done, reader is closed
                if(reader != null)
                {
                    reader.Close();
                }
            }
        }

    }
}
