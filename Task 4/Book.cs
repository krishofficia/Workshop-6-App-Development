

namespace Task_4;
using System;
using System.Collections.Generic;
using System.Linq;

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        List<Book> books = new List<Book>
        {
            new Book { Title = "C# Basics", Price = 950 },
            new Book { Title = "Advanced C#", Price = 1200 },
            new Book { Title = "ASP.NET Core", Price = 1500 },
            new Book { Title = "LINQ in Action", Price = 800 }
        };

        // Filter books priced above Rs. 1000
        var premiumBooks = books.Where(b => b.Price > 1000).ToList();

        Console.WriteLine("Premium Books (Price > 1000):");
        foreach (var book in premiumBooks)
        {
            Console.WriteLine($"{book.Title} - Rs. {book.Price}");
        }
    }
}

