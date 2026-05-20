using System;

namespace Day3_Activity6_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 1000; i++)
            {
                if (i % number == 0)
                {
                    Console.WriteLine("First Multiple: " + i);
                    break;
                }
            }
        }
    }
}