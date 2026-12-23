using Soenneker.Gdelt.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Gdelt.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class GdeltOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IGdeltOpenApiHttpClient _httpclient;

    public GdeltOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IGdeltOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://api.gdeltproject.org");
    }

    [Test]
    public async System.Threading.Tasks.Task UsesJsonUnlessFormatSpecified()
    {
        var capture = new CaptureHandler();
        using var client = new System.Net.Http.HttpClient(new GdeltFormatHandler { InnerHandler = capture });
        using var geo = await client.GetAsync("https://api.gdeltproject.org/api/v2/geo/geo?query=test");
        await Assert.That(capture.Query).IsEqualTo("?query=test&format=geojson");
        using var csv = await client.GetAsync("https://api.gdeltproject.org/api/v2/doc/doc?query=test&format=csv");
        await Assert.That(capture.Query).IsEqualTo("?query=test&format=csv");
    }
}
