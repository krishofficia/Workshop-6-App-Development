namespace Task_5;
using System;
using System.Collections.Generic;
using System.Linq;

class CashierSales
{
    public string Name { get; set; }
    public double Sales { get; set; }
}

class Applicant
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Music
{
    public string Title { get; set; }
    public int DurationInSeconds { get; set; }
}

class Program
{
    static void Main()
    {
        // --------- Aggregation Operators ---------
        List<CashierSales> sales = new List<CashierSales>
        {
            new CashierSales { Name = "Alice", Sales = 1200 },
            new CashierSales { Name = "Bob", Sales = 900 },
            new CashierSales { Name = "Charlie", Sales = 1500 },
            new CashierSales { Name = "David", Sales = 700 }
        };

        int totalCashiers = sales.Count();
        double totalSales = sales.Sum(s => s.Sales);
        double highestSales = sales.Max(s => s.Sales);
        double lowestSales = sales.Min(s => s.Sales);
        double averageSales = sales.Average(s => s.Sales);

        Console.WriteLine("----- Aggregation Operators -----");
        Console.WriteLine($"Total Cashiers: {totalCashiers}");
        Console.WriteLine($"Total Sales: {totalSales}");
        Console.WriteLine($"Highest Sales: {highestSales}");
        Console.WriteLine($"Lowest Sales: {lowestSales}");
        Console.WriteLine($"Average Sales: {averageSales}");
        Console.WriteLine();

        // --------- Quantifier Operators (Any / All) ---------
        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "John", Age = 17 },
            new Applicant { Name = "Emma", Age = 19 },
            new Applicant { Name = "Mike", Age = 16 }
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("----- Quantifier Operators -----");
        Console.WriteLine($"Any applicant under 18? {anyUnder18}");
        Console.WriteLine($"All applicants above 16? {allAbove16}");
        Console.WriteLine();

        // --------- Element Operators (First, Last, FirstOrDefault) ---------
        List<Music> songs = new List<Music>
        {
            new Music { Title = "Song1", DurationInSeconds = 180 },
            new Music { Title = "Song2", DurationInSeconds = 250 },
            new Music { Title = "Song3", DurationInSeconds = 300 },
            new Music { Title = "Song4", DurationInSeconds = 600 }
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.First(s => s.DurationInSeconds > 240);
        var firstAbove10Min = songs.FirstOrDefault(s => s.DurationInSeconds > 600);

        Console.WriteLine("----- Element Operators -----");
        Console.WriteLine($"First Song: {firstSong.Title}");
        Console.WriteLine($"Last Song: {lastSong.Title}");
        Console.WriteLine($"First Song Above 4 Min: {firstAbove4Min.Title}");
        Console.WriteLine(firstAbove10Min != null
            ? $"First Song Above 10 Min: {firstAbove10Min.Title}"
            : "No song longer than 10 minutes found.");
    }
}

