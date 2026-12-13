using System.Text.Json.Serialization;

namespace CurrencyWeatherTool.Models;

public class GeocodingResponse
{
    [JsonPropertyName("results")]
    public List<GeocodingLocation>? Results { get; set; }
}

public class GeocodingLocation
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("country")]
    public string Country { get; set; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}