using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CurrencyWeatherTool.Tests.Fakes
{
    public class FakeHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responseGenerator;

        public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responseGenerator) {
            _responseGenerator = responseGenerator
                ?? throw new ArgumentNullException(nameof(responseGenerator));
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var response = _responseGenerator(request);

            return Task.FromResult(response);
        }
    }
}
