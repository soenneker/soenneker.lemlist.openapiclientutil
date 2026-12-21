using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Lemlist.HttpClients.Abstract;
using Soenneker.Lemlist.OpenApiClientUtil.Abstract;
using Soenneker.Lemlist.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Lemlist.OpenApiClientUtil;

/// <inheritdoc cref="ILemlistOpenApiClientUtil" />
public sealed class LemlistOpenApiClientUtil : ILemlistOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<LemlistOpenApiClient> _client;

    public LemlistOpenApiClientUtil(ILemlistOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<LemlistOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (ILemlistOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new LemlistOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<LemlistOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
