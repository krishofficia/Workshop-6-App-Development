namespace Task_3;
using System;

public class Program
{
    // Method that receives an array and a condition (Func delegate)
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int num in numbers)
        {
            if (condition(num))
            {
                Console.WriteLine(num);
            }
        }
    }

    public static void Main()
    {
        int[] values = { 2, 5, 11, 14, 7, 20, 3 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(values, n => n % 2 == 0);    // condition: even numbers

        Console.WriteLine("\nNumbers Greater Than 10:");
        ProcessNumbers(values, n => n > 10);        // condition: >10
    }
}

