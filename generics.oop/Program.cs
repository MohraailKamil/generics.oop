
using generics.oop;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        var calculator = new CalculatorService();

        int sum = calculator.Add(10, 5);
        Console.WriteLine($"Add Result: {sum}");

        double multiply = calculator.Multiply(10.5, 2);
        Console.WriteLine($"Multiply Result: {multiply}");

        Console.WriteLine("\nSquare Report:");

        var reportService = new ReportService();
        var report = reportService.GenerateSquareReport(
            new List<int> { 2, 3, 6, 8 }
        );

        foreach (var item in report)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
