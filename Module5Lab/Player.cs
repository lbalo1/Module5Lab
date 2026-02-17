using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace Module5Lab
{
    //Declare the class
    internal class Player
    {
        //Attributes of the player class
        //Variables that describe the object - they are the
        //characteristics of this object
        private string name;
        private int score;
        private int livesLeft;
        //Constructor is a special method that creates a new instance
        // of the object when it is called
        //Constructor creates a Player object with no values in the atttributes
        public Player()
        {
            
        }
        //Constructor creates a Player and sets the name
        public Player(string name)
        {
            //Set the name attribute on the Player object to the value
            //that was passed to the constructor
            this.name = name;
        }
//Constructor creates a Player and sets the name and the number of lives
        public Player(string name, int startingLives){
            //Set the name attribute to the value passed into the constructor
            //and do the same for the lives attributes
            this.name = name;
            livesLeft = startingLives;
        }
        //Method for getting the score
        public int GetScore()
        {
            return score;
        } 
        //Method for adding points to the player's score
        public void AddPoints(int totalPoints)
        {
            //Increment the score by the total points passed to the method
            score += totalPoints;
        }
        //Method for killing off the player in the game
        public void Kill()
        {
            //Check if the player has any lives left, and if they do, we will decrement
            //them by one
            if (livesLeft > 0)
            {
                livesLeft--;
            }
        }
        //Method returns the number of lives left
        public int GetLivesLeft()
        {
            return livesLeft;
        }
    }
}