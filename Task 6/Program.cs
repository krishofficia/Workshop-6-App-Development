namespace Task_6;
using System;
using System.Collections.Generic;
using System.Linq;

// 1️⃣ Define your classes first

class Booking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}

class TourSummary
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public string Category { get; set; } // Domestic / International
    public double Price { get; set; }
    public int DurationInDay { get; set; }
}

// 2️⃣ Program class with Main method
class Program
{
    static void Main()
    {
        // Paste the LINQ code here (filter, project, sort, display)
        List<Booking> bookings = new List<Booking>
        {
            new Booking { CustomerName = "Alice", Destination = "Paris", Price = 15000, DurationInDay = 7, IsInternational = true },
            new Booking { CustomerName = "Bob", Destination = "Pokhara", Price = 12000, DurationInDay = 5, IsInternational = false },
            new Booking { CustomerName = "Charlie", Destination = "Dubai", Price = 9000, DurationInDay = 3, IsInternational = true },
            new Booking { CustomerName = "David", Destination = "Kathmandu", Price = 11000, DurationInDay = 6, IsInternational = false },
            new Booking { CustomerName = "Emma", Destination = "London", Price = 20000, DurationInDay = 8, IsInternational = true }
        };

        List<TourSummary> summary = bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4)
            .Select(b => new TourSummary
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price,
                DurationInDay = b.DurationInDay
            })
            .OrderBy(b => b.Category)
            .ThenBy(b => b.Price)
            .ToList();

        Console.WriteLine("----- Tour Summary Report -----\n");
        foreach (var tour in summary)
        {
            Console.WriteLine($"Customer: {tour.CustomerName}");
            Console.WriteLine($"Destination: {tour.Destination}");
            Console.WriteLine($"Category: {tour.Category}");
            Console.WriteLine($"Price: Rs. {tour.Price}");
            Console.WriteLine($"Duration: {tour.DurationInDay} days");
            Console.WriteLine(new string('-', 40));
        }
    }
}


