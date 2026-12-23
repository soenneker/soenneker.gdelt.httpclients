using System;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Gdelt.HttpClients;

internal sealed class GdeltFormatHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri!;
        string query = uri.Query.TrimStart('?');
        if (!query.Split('&').Any(p => p.StartsWith("format=", StringComparison.OrdinalIgnoreCase)))
        {
            string format = uri.Segments.Contains("geo/", StringComparer.OrdinalIgnoreCase) ? "geojson" : "json";
            request.RequestUri = new UriBuilder(uri) { Query = (query.Length == 0 ? "" : query + "&") + "format=" + format }.Uri;
        }
        return base.SendAsync(request, cancellationToken);
    }
}
