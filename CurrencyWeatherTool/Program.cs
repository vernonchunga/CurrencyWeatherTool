using System.Net.Http;
using System.Threading;
using CurrencyWeatherTool.Models;
using CurrencyWeatherTool.Services;

class Program
{
    private static CancellationTokenSource? _requestCancellation;

    static async Task Main()
    {
        Console.CancelKeyPress += (_, e) =>
        {
            if (_requestCancellation != null)
            {
                e.Cancel = true;
                _requestCancellation.Cancel();
            }
        };

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== CURRENCY AND WEATHER TOOL =====");
            Console.WriteLine("1. Currency Converter");
            Console.WriteLine("2. Weather Checker");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option: ");

            string? input = Console.ReadLine();

            switch (input?.Trim())
            {
                case "1":
                    await CurrencyConverterAsync();
                    break;

                case "2":
                    await WeatherCheckerAsync();
                    break;

                case "3":
                    running = false;
                    Console.WriteLine("Thank you for using the application.");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please select 1, 2 or 3.");
                    break;
            }
        }
    }

    static async Task CurrencyConverterAsync()
    {
        Console.WriteLine("\n===== CURRENCY CONVERTER =====");

        Console.Write("Enter source currency (e.g. USD): ");
        string? baseCurrency = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(baseCurrency))
        {
            Console.WriteLine("Source currency cannot be empty.");
            return;
        }

        baseCurrency = baseCurrency.Trim().ToUpperInvariant();

        Console.Write("Enter target currency (e.g. EUR): ");
        string? targetCurrency = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(targetCurrency))
        {
            Console.WriteLine("Target currency cannot be empty.");
            return;
        }

        targetCurrency = targetCurrency.Trim().ToUpperInvariant();

        Console.Write("Enter amount: ");
        string? amountInput = Console.ReadLine();

        if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Please enter a valid amount greater than zero.");
            return;
        }

        using var httpClient = new HttpClient();
        var currencyService = new CurrencyService(httpClient);

        using var cancellation = new CancellationTokenSource();
        _requestCancellation = cancellation;

        try
        {
            Console.WriteLine("\nFetching exchange rate...");
            Console.WriteLine("Press Ctrl+C to cancel the request.");

            ExchangeRate? exchangeRate =
                await currencyService.GetExchangeRateAsync(
                    baseCurrency,
                    targetCurrency,
                    cancellation.Token);

            if (exchangeRate == null)
            {
                Console.WriteLine("Unable to retrieve the exchange rate.");
                return;
            }

            decimal convertedAmount =
                currencyService.ConvertCurrency(amount, exchangeRate.Rate);

            Console.WriteLine("\n====== CONVERSION RESULT ======");
            Console.WriteLine(
                $"Exchange Rate: 1 {baseCurrency} = {exchangeRate.Rate} {targetCurrency}");

            Console.WriteLine(
                $"Original Amount: {amount:N2} {baseCurrency}");

            Console.WriteLine(
                $"Converted Amount: {convertedAmount:N2} {targetCurrency}");

            Console.WriteLine($"Rate Date: {exchangeRate.Date}");
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("\nUnable to retrieve the exchange rate.");
            Console.WriteLine(
                "Please check that both currency codes are valid and supported.");
            Console.WriteLine(
                "There may also be a temporary network or API problem.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nCurrency conversion request was cancelled.");
        }
        finally
        {
            _requestCancellation = null;
        }
    }

    static async Task WeatherCheckerAsync()
    {
        Console.WriteLine("\n===== WEATHER CHECKER =====");

        Console.Write("Enter city name: ");
        string? city = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(city))
        {
            Console.WriteLine("City name cannot be empty.");
            return;
        }

        using var httpClient = new HttpClient();
        var weatherService = new WeatherService(httpClient);

        using var cancellation = new CancellationTokenSource();
        _requestCancellation = cancellation;

        try
        {
            Console.WriteLine("\nFetching weather information...");
            Console.WriteLine("Press Ctrl+C to cancel the request.");

            var result = await weatherService.GetWeatherAsync(
                city.Trim(),
                cancellation.Token);

            if (result.Location == null || result.Weather?.Current == null)
            {
                Console.WriteLine(
                    "Unable to find weather information for that city.");
                Console.WriteLine("Please check the city name and try again.");
                return;
            }

            var location = result.Location;
            var current = result.Weather.Current;

            Console.WriteLine("\n====== CURRENT WEATHER ======");
            Console.WriteLine($"City: {location.Name}");
            Console.WriteLine($"Country: {location.Country}");
            Console.WriteLine($"Temperature: {current.Temperature} °C");
            Console.WriteLine($"Feels Like: {current.FeelsLike} °C");
            Console.WriteLine($"Humidity: {current.Humidity}%");
            Console.WriteLine($"Precipitation: {current.Precipitation} mm");
            Console.WriteLine($"Wind Speed: {current.WindSpeed} km/h");
            Console.WriteLine($"Weather Code: {current.WeatherCode}");
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("\nUnable to retrieve weather information.");
            Console.WriteLine(
                "Please check your internet connection and try again.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nWeather request was cancelled.");
        }
        finally
        {
            _requestCancellation = null;
        }
    }
}