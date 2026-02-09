// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main()
    {
        int num1 = 20;
        int num2 = 5;

        Console.WriteLine($"Sum: {Add(num1, num2)}");
        Console.WriteLine($"Difference: {Subtract(num1, num2)}");
        Console.WriteLine($"Product: {Multiply(num1, num2)}");

        if (num1 % num2 == 0)
        {
            Console.WriteLine($"Quotient: {DivideInt(num1, num2)}");
        }
        else
        {
            Console.WriteLine($"Quotient: {DivideDecimal(num1, num2):F2}");
        }
    }

    static int Add(int a, int b) => a + b;
    static int Subtract(int a, int b) => a - b;
    static int Multiply(int a, int b) => a * b;

    static int DivideInt(int a, int b) => a / b;
    static double DivideDecimal(int a, int b) => (double)a / b;
}
