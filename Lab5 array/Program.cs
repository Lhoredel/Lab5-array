using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];    
            int evenCount = 0;
            int oddCount = 0;
            int divisibleByThreeCount = 0;

            Console.WriteLine("Enter 10 integers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"Number {i + 1}: ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
                if (numbers[i] % 2 == 0)
                {
                    evenCount++;
                }
                else
                {
                    oddCount++;
                }
                if (numbers[i] % 3 == 0)
                {
                    divisibleByThreeCount++;
                }
                Console.WriteLine($"\n Result");
                Console.WriteLine($"Even Number: {evenCount}");
                Console.WriteLine($"Odd Number: {oddCount}");
                Console.WriteLine($"Divisible by 3: {divisibleByThreeCount}");
            }
            Console.WriteLine("\nFinal Results:");
            Console.WriteLine($"Total Even Numbers: {evenCount}");
            Console.WriteLine($"Total Odd Numbers: {oddCount}");
            Console.WriteLine($"Total Numbers Divisible by 3: {divisibleByThreeCount}");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
