using System.Net.Http;

namespace InsuranceSite.BackEnd.Infrastructure.Services.HttpClient
{
    public interface IEitHttpClientFactory
    {
        System.Net.Http.HttpClient CreateClient(string name);
    }
}
