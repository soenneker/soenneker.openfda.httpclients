using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.OpenFda.HttpClients.Abstract;

/// <summary>
/// Provides the cached openFDA HTTP client with optional Basic authentication.
/// </summary>
public interface IOpenFdaOpenApiHttpClient: IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached client for openFDA requests.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
