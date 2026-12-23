using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Gdelt.HttpClients.Tests;

internal sealed class CaptureHandler : HttpMessageHandler
{
    public string? Authorization { get; private set; }
    public string? Query { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Authorization = request.Headers.Authorization?.ToString();
        Query = request.RequestUri!.Query;
        return Task.FromResult(new HttpResponseMessage());
    }
}



