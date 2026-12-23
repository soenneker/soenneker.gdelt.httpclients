using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Gdelt.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Gdelt.
/// </summary>
public interface IGdeltOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for Gdelt requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


