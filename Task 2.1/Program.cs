namespace Task_2._1;
using System;

public class Program
{
    // Delegate for discount strategies
    public delegate double DiscountStrategy(double price);


    // --- Discount Methods ---
    public static double FestivalDiscount(double price) => price * 0.80;   // 20% off
    public static double SeasonalDiscount(double price) => price * 0.90;   // 10% off
    public static double NoDiscount(double price) => price;                // No discount


    // 2.1 Method that takes original price + strategy delegate
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }


    public static void Main()
    {
        double price = 1000;

        // 2.2 Call CalculateFinalPrice with all discount strategies
        Console.WriteLine("Original Price: " + price);

        Console.WriteLine("Festival Discount Price: " +
            CalculateFinalPrice(price, FestivalDiscount));

        Console.WriteLine("Seasonal Discount Price: " +
            CalculateFinalPrice(price, SeasonalDiscount));

        Console.WriteLine("No Discount Price: " +
            CalculateFinalPrice(price, NoDiscount));


        // 2.3 Call CalculateFinalPrice with a lambda expression (30% off)
        Console.WriteLine("Lambda 30% Discount Price: " +
            CalculateFinalPrice(price, p => p * 0.70));
    }
}

