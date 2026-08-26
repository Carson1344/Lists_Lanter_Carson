using System;
using System.Collections.Generic;

namespace List_Houston_Morgan
{

    class Program
    {

        static void Main(string[] args)
        { // Initialize a list of initial games
            List<string> games = new List<string>
            {
                "Mouse PI For hire",
                "Doom Eternal",
                "Borderlands 2",
                "Assasins Creed 3",
                "Marvel Rivals"

            };
            // Initialize an array of additional games to add later
            string[] otherGames = new string[]
                {
                "Alice in Madness Returns",
                "Farcry 5"
                };
            // Display each game currently in the list
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }
            // Display the initial count of games
            Console.WriteLine($"Games in list: {games.Count}");

            games.AddRange(otherGames);
            // Display the updated count of games
            Console.WriteLine($"\nGames in list{games.Count}");
            // Check if a specific game exists; print a message or add it if missing
            if (games.Contains("Assasins Creed 3"))
            {
                Console.WriteLine("\nCONNOR KENWAY IS IN THE HOUSE!");
            }
            else
            {
                games.Add("Assasins Creed 3");
            }
            // Remove an item at a specific index if it is within bounds

            int myInt = 6;

            if (myInt < games.Count)
            {
                games.RemoveAt(myInt);
            }
            else
            {// Display all items currently in the list
                Console.WriteLine("\nGames not found!");
            }

                        Console.WriteLine("\nAll games in the list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }
            // Sort the list alphabetically
            games.Sort();

            Console.WriteLine("\nSorted games list:");
            foreach(string game in games)
                {
                Console.WriteLine(game);
            }
            // Copy the contents of the list to an array, then clear the list
            string[] newlist = new string[games.Count];

            games.CopyTo(newlist);

            games.Clear();
            // Display the contents of the new array copy
            Console.WriteLine("\nNew List:");
            foreach (string game in newlist)
            {
                Console.WriteLine(game);
            }
                  }
             }
        }
