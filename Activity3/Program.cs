using System;

namespace Day3_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string secretWord = "CSharp";
            string guess = "";

            while (guess != secretWord)
            {
                Console.Write("Guess the word: ");
                guess = Console.ReadLine();
            }

            Console.WriteLine("Access Granted");
        }
    }
}