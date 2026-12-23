using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Gdelt.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Gdelt.HttpClients;

public sealed class GdeltOpenApiHttpClient : IGdeltOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.gdeltproject.org";

    public GdeltOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(GdeltOpenApiHttpClient), (config: _config, baseUrl: _config["Gdelt:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var origin = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = origin,
                AllowAutoRedirect = false,
                DelegatingHandlerFactories = [() => new GdeltFormatHandler()]
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(GdeltOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(GdeltOpenApiHttpClient));
    }
}




