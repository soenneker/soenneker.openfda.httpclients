using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.OpenFda.HttpClients.Registrars;
using Soenneker.OpenFda.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.OpenFda.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class OpenFdaOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IOpenFdaOpenApiHttpClient _httpclient;

    public OpenFdaOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IOpenFdaOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://api.fda.gov");
    }

    [Test]
    public async System.Threading.Tasks.Task EncodesApiKeyAsBasicUsername()
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["OpenFda:ApiKey"] = "test";
        await using var services = new ServiceCollection().AddLogging().AddSingleton(config)
            .AddOpenFdaOpenApiHttpClientAsSingleton().BuildServiceProvider();
        var provider = services.GetRequiredService<IOpenFdaOpenApiHttpClient>();
        var client = await provider.Get();
        await Assert.That(client.DefaultRequestHeaders.Authorization?.ToString()).IsEqualTo("Basic dGVzdDo=");
    }
}

