using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using CurrencyWeatherTool.Models;

namespace CurrencyWeatherTool.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ExchangeRate?> GetExchangeRateAsync(
            string baseCurrency,
            string targetCurrency,
            CancellationToken cancellationToken)
        {
            string url = $"https://api.frankfurter.dev/v2/rate/{baseCurrency}/{targetCurrency}";
            using HttpResponseMessage response = await _httpClient.GetAsync(url, cancellationToken);

            response.EnsureSuccessStatusCode();

            string responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            return JsonSerializer.Deserialize<ExchangeRate>(
                responseContent);
            
        }

        public decimal ConvertCurrency(decimal amount, decimal exchangeRate)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(amount),
                    "Amount must be greater than 0.");
            }

            if (exchangeRate <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(exchangeRate),
                    "Exchange rate must be greater than 0.");
            }

            return amount * exchangeRate;

        }
    }
}
