using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace InsuranceSite.BackEnd.Infrastructure.Services.HttpClient
{
    public class EitHttpClientFactory : IEitHttpClientFactory
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<EitHttpClientFactory> _logger;

        public EitHttpClientFactory(IHttpClientFactory httpClientFactory, ILogger<EitHttpClientFactory> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public System.Net.Http.HttpClient CreateClient(string name)
        {
            _logger.LogDebug("Creating HttpClient with name: {ClientName}", name);
            return _httpClientFactory.CreateClient(name);
        }
    }
}
