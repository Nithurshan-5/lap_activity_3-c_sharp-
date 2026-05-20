using System;

namespace Day3_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a positive number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }

            Console.WriteLine("Total Sum = " + sum);
        }
    }
}