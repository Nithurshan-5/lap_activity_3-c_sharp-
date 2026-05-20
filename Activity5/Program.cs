using System;

namespace Day3_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("1. Say Hello");
                Console.WriteLine("2. Say Goodbye");
                Console.WriteLine("3. Exit");

                Console.Write("Enter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Hello!");
                        break;

                    case 2:
                        Console.WriteLine("Goodbye!");
                        break;

                    case 3:
                        Console.WriteLine("Program Ended");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }

                Console.WriteLine();

            } while (choice != 3);
        }
    }
}