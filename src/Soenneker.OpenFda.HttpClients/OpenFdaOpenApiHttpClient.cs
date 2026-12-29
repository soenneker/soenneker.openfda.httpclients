using System.Collections.Generic;
using System.Text;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.OpenFda.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.OpenFda.HttpClients;

public sealed class OpenFdaOpenApiHttpClient : IOpenFdaOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.fda.gov";

    public OpenFdaOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(OpenFdaOpenApiHttpClient), (config: _config, baseUrl: _config["OpenFda:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var origin = new Uri(state.baseUrl);
            string? key = state.config["OpenFda:ApiKey"];
            var headers = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(key))
            {
                if (origin.Scheme != Uri.UriSchemeHttps)
                    throw new InvalidOperationException("openFDA API keys require HTTPS.");

                headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(key + ":"));
            }

            return new HttpClientOptions
            {
                BaseAddress = origin,
                DefaultRequestHeaders = headers,
                AllowAutoRedirect = false
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(OpenFdaOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(OpenFdaOpenApiHttpClient));
    }
}
