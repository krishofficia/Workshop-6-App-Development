namespace Task_2;
using System;

public class Program
{
    // 1️⃣ Delegate that accepts two integers and returns an integer
    public delegate int Calculate(int a, int b);

    // Add method
    public static int Add(int a, int b) => a + b;

    // Subtract method
    public static int Subtract(int a, int b) => a - b;



    // 2️⃣ Delegate for discount strategy
    public delegate double DiscountStrategy(double price);

    // Festival discount → 20% off
    public static double FestivalDiscount(double price) => price * 0.80;

    // Seasonal discount → 10% off
    public static double SeasonalDiscount(double price) => price * 0.90;

    // No discount → return price unchanged
    public static double NoDiscount(double price) => price;



    public static void Main()
    {
        // --- Using the Calculate delegate ---
        Calculate calcAdd = Add;
        Calculate calcSubtract = Subtract;

        Console.WriteLine("Add (10 + 5): " + calcAdd(10, 5));
        Console.WriteLine("Subtract (10 - 5): " + calcSubtract(10, 5));


        // --- Using the DiscountStrategy delegate ---
        double price = 1000;

        DiscountStrategy festival = FestivalDiscount;
        DiscountStrategy seasonal = SeasonalDiscount;
        DiscountStrategy none = NoDiscount;

        Console.WriteLine("\nOriginal Price: " + price);
        Console.WriteLine("Festival Discount: " + festival(price));
        Console.WriteLine("Seasonal Discount: " + seasonal(price));
        Console.WriteLine("No Discount: " + none(price));
    }
}

