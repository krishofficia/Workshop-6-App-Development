
namespace Task_4;
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public double Grade { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Name = "Krish", Grade = 92 },
            new Student { Name = "Aarav", Grade = 95 },
            new Student { Name = "Maya", Grade = 89 },
            new Student { Name = "Sita", Grade = 98 }
        };

        // Sort students alphabetically by Name
        var sortedStudents = students.OrderBy(s => s.Name).ToList();

        Console.WriteLine("Students Sorted Alphabetically:");
        foreach (var student in sortedStudents)
        {
            Console.WriteLine(student.Name);
        }
    }
}

