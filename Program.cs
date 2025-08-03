using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[3];

                Console.WriteLine("Multiplication Table Generator");

                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.Write($"Enter number #{i + 1}: ");
                    while (!int.TryParse(Console.ReadLine(), out numbers[i]))
                    {
                        Console.Write("Invalid input. Enter a whole number: ");
                    }
                }

                Console.WriteLine("\n Multiplication Tables:");

                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.WriteLine($"\n Table for {numbers[i]}:");
                    for (int j = 1; j <= 10; j++)
                    {
                        Console.WriteLine($"{numbers[i]} x {j} = {numbers[i] * j}");
                    }
                }
            
        }

    }
}

