using CurrencyWeatherTool.Services;
using CurrencyWeatherTool.Tests.Fakes;
using System.Net;
using System.Text;

namespace CurrencyWeatherTool.Tests
{
    public class CurrencyServiceTests
    {
        private readonly CurrencyService _currencyService;

        public CurrencyServiceTests()
        {
            _currencyService = new CurrencyService(new HttpClient());
        }

        [Fact]
        public void ConvertCurrency_ReturnsCorrectAmount()
        {
            decimal result = _currencyService.ConvertCurrency(500m, 0.85m);

            Assert.Equal(425m, result);
        }

        [Fact]
        public void ConvertCurrency_ThrowsExceptionWhenAmountZero()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _currencyService.ConvertCurrency(0m, 0.85m));
        }

        [Fact]
        public void ConvertCurrency_ThrowsExceptionWhenAmountNegative()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _currencyService.ConvertCurrency(-500m, 0.85m));
        }

        [Fact]
        public void ConvertCurrency_ThrowsExceptionOnZeroRate()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _currencyService.ConvertCurrency(500m, 0m));
        }

        [Fact]
        public void ConvertCurrency_ThrowsExceptionOnNegativeRate()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _currencyService.ConvertCurrency(500m, -0.85m));
        }

        [Fact]
        public async Task GetExchangeRateAsync_ReturnsExpectedRate()
        {
            var fakeJson = "{\"date\":\"2026-12-11\",\"base\":\"USD\",\"quote\":\"EUR\",\"rate\":0.85}";

            var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(fakeJson, Encoding.UTF8, "application/json")
            });

            var httpClient = new HttpClient(handler);

            var service = new CurrencyService(httpClient);

            var result = await service.GetExchangeRateAsync("USD", "EUR", CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(0.85m, result.Rate);
        }

        [Fact]
        public async Task GetExchangeRateAsync_ThrowsExceptionWhenApiReturns404()
        {
            var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

            var httpClient = new HttpClient(handler);

            var service = new CurrencyService(httpClient);

            await Assert.ThrowsAsync<HttpRequestException>(() => service.GetExchangeRateAsync("USD", "EUR", CancellationToken.None));
        }

        [Fact]
        public async Task GetExchangeRateAsync_ThrowsOperationCanceledExceptionWhenCancelled()
        {
            var cancellationToken = new CancellationTokenSource();
            cancellationToken.Cancel();

            var handler = new FakeHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));

            var httpClient = new HttpClient(handler);

            var service = new CurrencyService(httpClient);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            service.GetExchangeRateAsync("USD", "EUR", cancellationToken.Token));
        }
    }
}
