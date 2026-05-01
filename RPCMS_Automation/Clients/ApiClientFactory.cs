using RPCMS.Automation.Tests.Configuration;
using RestSharp;

namespace RPCMS.Automation.Tests.Clients;

public static class ApiClientFactory
{
    public static RestClient Create(ApiSettings settings)
    {
        var options = new RestClientOptions(settings.BaseUrl)
        {
            ThrowOnAnyError = false,
            Timeout = TimeSpan.FromSeconds(30)
        };

        return new RestClient(options);
    }
}
