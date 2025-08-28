using System;

namespace PracticeSets
{
    class Program
    {
        static void Main(string[] args)
        {
            
                // Count from 10 down to 1
                for (int i = 10; i >= 1; i--)
                {
                    Console.WriteLine(i);
                }
                Console.WriteLine();


               // Program that prints odd numbers from 1 to 50
                for (int i = 1; i <= 50; i++) 
                {
                    if (i % 2 != 0)
                    {
                        Console.WriteLine(i);
                    }
                }
                Console.WriteLine();

                // program that calculates the power of a base number raised to an exponent without using built-in functions
                Console.Write("Enter base number:");
                int baseNum = Convert.ToInt32(Console.ReadLine());
                
                Console.Write("Enter exponent:");
                int exponent = Convert.ToInt32(Console.ReadLine());

                long result = 1;

                for (int i = 1; i <= exponent; i++)
                {
                    result *= baseNum;
                }

                Console.WriteLine($"{baseNum} raised to the power of {exponent} is {result}");
                Console.WriteLine();

                // Program that calculates the sum of the squares of the first 10 natural numbers
                int sum = 0;

                for (int i = 1; i <= 10; i++)
                {
                sum += i * i;
                }
                Console.WriteLine(sum);
                Console.WriteLine();

                 // Program that calculates the sum of all odd digits in a given number
                Console.Write("Enter a number: ");
                int number = Convert.ToInt32(Console.ReadLine());

                int sumNum = 0;

                while (number != 0)
                {
                    int digit = number % 10;
                    if (digit % 2 != 0)
                    {
                        sum += digit;
                    }
                    number /= 10;
                }

                Console.WriteLine($"Sum of odd digits: {sumNum}");
        }
    }
}
