using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Echo
{
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    internal class DifficultyManager
    {
        // Fields
        private Difficulty difficulty;
        private List<double> chances;
        private string filename;

        // Properties
        public Difficulty Difficulty { get { return difficulty; } set { difficulty = value; } }

        public DifficultyManager()
        {
            difficulty = Difficulty.Medium;
            chances = new List<double>();
            filename = "../../../chances.txt";
        }

        /// <summary>
        /// Returns a list of chances for different types of enemies to spawn for that mode based on the chances.txt
        /// </summary>
        /// <returns></returns>
        public List<double> LoadEnemyChances()
        {
            // CHANCES.TXT OUTLINE
            // name of mode|# collectibles to spawn|strength points added to enemies|chance of speedster|chance of vanilla|chance of tank  -  ALL FOR EASY
            // name of mode|# collectibles to spawn|strength points added to enemies|chance of speedster|chance of vanilla|chance of tank  -  ALL FOR MEDIUM
            // name of mode|# collectibles to spawn|strength points added to enemies|chance of speedster|chance of vanilla|chance of tank  -  ALL FOR HARD

            // Declare variables
            string line;
            string[] chanceData;
            string mode;
            double speedsterChance;
            double vanillaChance;
            double tankChance;

            // Reset the chances
            chances.Clear();

            // Enter try for exception handling
            try
            {
                using (StreamReader reader = new StreamReader(filename))
                {

                    while ((line = reader.ReadLine()) != null)
                    {
                        try
                        {
                            // Split the line to get the critter parameters
                            chanceData = line.Split('|');

                            // Assign the name of the mode to a variable
                            mode = chanceData[0];

                            // Switch through the difficulty to find which dificulty was chosen by the player
                            switch (difficulty)
                            {
                                case Difficulty.Easy:
                                    if (mode == "easy")
                                    {
                                        // Assign enemy chance data to variables
                                        speedsterChance = double.Parse(chanceData[1]);
                                        vanillaChance = double.Parse(chanceData[2]);
                                        tankChance = double.Parse(chanceData[3]);

                                        // Add the each enemy's chance data to the list of chances
                                        chances.Add(speedsterChance);
                                        chances.Add(vanillaChance);
                                        chances.Add(tankChance);
                                    }
                                    break;
                                case Difficulty.Medium:
                                    if (mode == "medium")
                                    {
                                        // Assign enemy chance data to variables
                                        speedsterChance = double.Parse(chanceData[1]);
                                        vanillaChance = double.Parse(chanceData[2]);
                                        tankChance = double.Parse(chanceData[3]);

                                        // Add the each enemy's chance data to the list of chances
                                        chances.Add(speedsterChance);
                                        chances.Add(vanillaChance);
                                        chances.Add(tankChance);
                                    }
                                    break;
                                case Difficulty.Hard:
                                    if (mode == "hard")
                                    {
                                        // Assign enemy chance data to variables
                                        speedsterChance = double.Parse(chanceData[1]);
                                        vanillaChance = double.Parse(chanceData[2]);
                                        tankChance = double.Parse(chanceData[3]);

                                        // Add the each enemy's chance data to the list of chances
                                        chances.Add(speedsterChance);
                                        chances.Add(vanillaChance);
                                        chances.Add(tankChance);
                                    }
                                    break;

                            }
                        }
                        // Handle exceptions
                        catch (Exception e)
                        {
                            Console.WriteLine(e.ToString());
                        }
                    }
                }
            }
            // Handle exceptions
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }

            // Return the list of chances
            return chances;
        }
    }
}
