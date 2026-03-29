using CloudflareAI.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CloudflareAI;


internal interface ICloudflareClientFactory
{
    CloudflareClient GetClient();
}

internal class CloudflareClientFactory : ICloudflareClientFactory
{
    protected IOptions<CloudflareOptions> CloudflareOptions { get; }
    protected Lazy<CloudflareClient> LazyCloudflareClient { get; }

    public CloudflareClientFactory(IOptions<CloudflareOptions> cloudflareOptions) {
        CloudflareOptions = cloudflareOptions;
        LazyCloudflareClient=new Lazy<CloudflareClient>(InitializeClient);
    }

    private CloudflareClient InitializeClient()
    {
        return new CloudflareClient(CloudflareOptions.Value);
    }

    public CloudflareClient GetClient()=> LazyCloudflareClient.Value;
}


internal sealed class CloudflareClient : IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly bool _disposeHttpClient;
    private readonly CloudflareOptions _options;

    public CloudflareClient(CloudflareOptions options)
        : this(options, httpClient: null)
    {
    }

    public CloudflareClient(CloudflareOptions options, HttpClient? httpClient)
    {
        ArgumentNullException.ThrowIfNull(options);

        _options = options;
        _httpClient = httpClient ?? new HttpClient();
        _disposeHttpClient = httpClient is null;

        ConfigureHttpClient(_httpClient, options);
    }


    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage requestMessage, CancellationToken cancellationToken) { 
        return await _httpClient.SendAsync(requestMessage, cancellationToken).ConfigureAwait(false);
    }

    public string GetPath(string path)
    {
        return $"accounts/{_options.AccountId}/{path.TrimStart('/')}";
    }

    private void ConfigureHttpClient(HttpClient httpClient, CloudflareOptions options)
    {
        httpClient.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
        _options.AuthHandler?.ApplyAuthentication(httpClient);
        httpClient.DefaultRequestHeaders.Accept.Clear();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }
    public void Dispose()
    {
        if (_disposeHttpClient)
        {
            _httpClient.Dispose();
        }
    }

}