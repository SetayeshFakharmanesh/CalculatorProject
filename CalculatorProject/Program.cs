using System;

namespace CalculatorProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== Simple Calculator =====");
            Console.WriteLine("Created by Setayesh");
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nChoose an operation:");
            Console.WriteLine("1. Addition (+)");
            Console.WriteLine("2. Subtraction (-)");
            Console.WriteLine("3. Multiplication (*)");
            Console.WriteLine("4. Division (/)");

            Console.Write("Your choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine($"Result = {num1 + num2}");
                    break;

                case 2:
                    Console.WriteLine($"Result = {num1 - num2}");
                    break;

                case 3:
                    Console.WriteLine($"Result = {num1 * num2}");
                    break;

                case 4:
                    if (num2 != 0)
                    {
                    Console.WriteLine($"Result = {num1 / num2}");
                    }
                    else
                    {
                    Console.WriteLine("Cannot divide by zero.");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
          }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
