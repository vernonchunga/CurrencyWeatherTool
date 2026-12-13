using System;
using System.Text.Json.Serialization;

namespace CurrencyWeatherTool.Models
{
    public class ExchangeRate
    {
        [JsonPropertyName("date")]
        public DateOnly Date {  get; set; }

        [JsonPropertyName("base")]
        public string? CurrencyBase {  get; set; }

        [JsonPropertyName("quote")]
        public string? CurrencyQuote { get; set; }

        [JsonPropertyName("rate")]
        public decimal Rate { get; set; }
    }
}
