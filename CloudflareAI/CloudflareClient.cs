using CloudflareAI.Options;
using System.Net.Http.Headers;

namespace CloudflareAI;

/// <summary>
/// 封装用于调用 Cloudflare REST API 的 HTTP 客户端。
/// </summary>
internal sealed class CloudflareClient
{
    private readonly HttpClient _httpClient;
    private readonly CloudflareOptions _options;

    public CloudflareClient(HttpClient httpClient, Microsoft.Extensions.Options.IOptions<CloudflareOptions> options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);

        _httpClient = httpClient;
        _options = options.Value;
    }

    public static void ConfigureHttpClient(HttpClient httpClient, CloudflareOptions options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        ArgumentNullException.ThrowIfNull(options);

        options.Validate();

        httpClient.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
        httpClient.DefaultRequestHeaders.Accept.Clear();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        options.AuthHandler!.ApplyAuthentication(httpClient);
    }

    /// <summary>
    /// 向已配置的 Cloudflare 端点发送请求。
    /// </summary>
    public Task<HttpResponseMessage> SendAsync(HttpRequestMessage requestMessage, HttpCompletionOption completionOption, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requestMessage);
        return _httpClient.SendAsync(requestMessage, completionOption, cancellationToken);
    }

    /// <summary>
    /// 为 Cloudflare v4 端点构建带账户作用域的相对路径。
    /// </summary>
    public string GetPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return $"accounts/{_options.AccountId}/{path.TrimStart('/')}";
    }
}
