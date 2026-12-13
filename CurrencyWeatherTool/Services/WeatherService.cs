using System.Text.Json;
using CurrencyWeatherTool.Models;

namespace CurrencyWeatherTool.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(GeocodingLocation? Location, WeatherResponse? Weather)>
        GetWeatherAsync(string city, CancellationToken cancellationToken)
    {
        string encodedCity = Uri.EscapeDataString(city);

        // First, find the city's geographical coordinates.
        string geocodingUrl =
            $"https://geocoding-api.open-meteo.com/v1/search?name={encodedCity}&count=1&language=en&format=json";

        using HttpResponseMessage geocodingResponse =
            await _httpClient.GetAsync(geocodingUrl, cancellationToken);

        geocodingResponse.EnsureSuccessStatusCode();

        string geocodingContent =
            await geocodingResponse.Content.ReadAsStringAsync(cancellationToken);

        GeocodingResponse? geocodingResult =
            JsonSerializer.Deserialize<GeocodingResponse>(geocodingContent);

        GeocodingLocation? location =
            geocodingResult?.Results?.FirstOrDefault();

        if (location == null)
        {
            return (null, null);
        }

        // Use the coordinates to retrieve the current weather.
        string weatherUrl =
            $"https://api.open-meteo.com/v1/forecast?latitude={location.Latitude}&longitude={location.Longitude}&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m&timezone=auto";

        using HttpResponseMessage weatherResponse =
            await _httpClient.GetAsync(weatherUrl, cancellationToken);

        weatherResponse.EnsureSuccessStatusCode();

        string weatherContent =
            await weatherResponse.Content.ReadAsStringAsync(cancellationToken);

        WeatherResponse? weather =
            JsonSerializer.Deserialize<WeatherResponse>(weatherContent);

        return (location, weather);
    }
}