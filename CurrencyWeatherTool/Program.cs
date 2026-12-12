using System;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("==============================");
            Console.WriteLine("CURRENCY & WEATHER TOOL");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Currency Converter");
            Console.WriteLine("2. Weather Checker");
            Console.WriteLine("3. Exit");

            Console.WriteLine("Select an option.");

            string? input = Console.ReadLine();

            if (input == null)
            {
                running = false;
                continue;
            }

            string decision = input.Trim();

            switch (decision)
            {
                case "1":
                    CurrencyConverter();
                    break;

                case "2":
                    WeatherChecker();
                    break;

                case "3":
                    running = false;
                    Console.WriteLine("Thank you for using the app, Goodbye.");
                    break;

                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }         
        }
    }

    static void CurrencyConverter()
    {
        Console.WriteLine("Currency Converter selected.");
    }

    static void WeatherChecker()
    {
        Console.WriteLine("Weather Checker selected.");
    }
}