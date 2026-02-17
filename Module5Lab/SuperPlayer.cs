using System;

namespace Module5Lab
{
    internal class SuperPlayer : Player
    {
        //SuperPlayer is the child of player
        //it inherits everything that player has (attributes and methods) plus
        //It has its own additional method
        public void Fly()
        {
            Console.WriteLine("SuperPlayer is flying!");
        }
    }
}