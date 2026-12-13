# Currency and Weather Tool

A C# console application that provides currency conversion and
current weather information using public APIs.

## Features

### Currency Converter
- Converts between supported currencies.
- Retrieves exchange rates from the Frankfurter API.
- Validates user input.
- Handles invalid currency codes and API errors.
- Supports cancellation of API requests.

### Weather Checker
- Retrieves weather information using a city name.
- Uses the Open-Meteo Geocoding API to obtain geographical coordinates.
- Retrieves current weather information using the Open-Meteo Forecast API.
- Displays temperature, humidity, precipitation and wind speed.
- Handles invalid city names and network errors.
- Supports cancellation of API requests.

## Technologies Used

- C#
- .NET 10
- HttpClient
- Async/Await
- CancellationToken
- System.Text.Json
- xUnit

## APIs Used

### Frankfurter API
https://api.frankfurter.dev/

Used to retrieve currency exchange rates.

Note: Frankfurter provides reference exchange rates and should not
be treated as a live trading or financial transaction service.

### Open-Meteo API
https://open-meteo.com/

Used to retrieve geographical coordinates and weather information.

## Project Structure

CurrencyWeatherTool/
- Models/
  - ExchangeRate.cs
  - WeatherResponse.cs
  - GeocodingResponse.cs
- Services/
  - CurrencyService.cs
  - WeatherService.cs
- Program.cs

CurrencyWeatherTool.Tests/
- CurrencyServiceTests.cs
- Fakes/
  - FakeHttpMessageHandler.cs

## Requirements

- .NET 10 SDK
- Internet connection

## Running the Application

Clone the repository:

    git clone https://github.com/vernonchunga/CurrencyWeatherTool.git

Navigate to the project directory:

    cd CurrencyWeatherTool

Run the application:

    dotnet run --project CurrencyWeatherTool

## Running Tests

Execute:

    dotnet test

## Architecture

The application follows a simple separation of responsibilities.

Models represent the data returned by the external APIs.

Services handle API communication, JSON deserialization and
currency conversion logic.

Program.cs handles user interaction, input validation and
displays the results.

HttpClient is injected into the service classes through their
constructors, making the services easier to test using a
custom HttpMessageHandler.

## Why Async/Await?

Asynchronous programming is useful when communicating with
external APIs because HTTP requests involve waiting for network
responses.

Using async and await allows the application to wait for these
operations without unnecessarily blocking the executing thread.

Local calculations, such as multiplying an amount by an
exchange rate, are performed synchronously because they are
quick operations that do not require asynchronous execution.

## Assumptions and Limitations

- An internet connection is required.
- Only currencies supported by Frankfurter can be converted.
- Exchange rates are reference rates and may not represent
  real-time market prices.
- Weather information depends on the availability and coverage
  of Open-Meteo.
- Weather information is retrieved using the selected city's
  geographical coordinates.
- The application is a console-based tool and does not store
  user data.