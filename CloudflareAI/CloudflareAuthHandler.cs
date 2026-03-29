using System.Net.Http.Headers;

namespace CloudflareAI;

/// <summary>
/// 为发往 Cloudflare API 的请求应用身份验证请求头。
/// </summary>
public interface ICloudflareAuthHandler
{
    /// <summary>
    /// 使用所需的身份验证请求头更新 <see cref="HttpClient"/>。
    /// </summary>
    void ApplyAuthentication(HttpClient httpClient);
}

internal sealed class TokenAuthCloudflareHandler : ICloudflareAuthHandler
{
    // 认证邮箱请求头名称
    private const string AuthEmailHeaderName = "X-Auth-Email";
    // 认证密钥请求头名称
    private const string AuthKeyHeaderName = "X-Auth-Key";

    private readonly string _apiToken;

    public TokenAuthCloudflareHandler(string apiToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiToken);
        _apiToken = apiToken;
    }

    public void ApplyAuthentication(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
        httpClient.DefaultRequestHeaders.Remove(AuthEmailHeaderName);
        httpClient.DefaultRequestHeaders.Remove(AuthKeyHeaderName);
    }
}

internal sealed class EmailAuthCloudflareHandler : ICloudflareAuthHandler
{
    // 认证邮箱请求头名称
    private const string AuthEmailHeaderName = "X-Auth-Email";
    // 认证密钥请求头名称
    private const string AuthKeyHeaderName = "X-Auth-Key";

    private readonly string _authEmail;
    private readonly string _authKey;

    public EmailAuthCloudflareHandler(string authEmail, string authKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(authKey);

        _authEmail = authEmail;
        _authKey = authKey;
    }

    public void ApplyAuthentication(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);

        httpClient.DefaultRequestHeaders.Authorization = null;
        httpClient.DefaultRequestHeaders.Remove(AuthEmailHeaderName);
        httpClient.DefaultRequestHeaders.Remove(AuthKeyHeaderName);
        httpClient.DefaultRequestHeaders.Add(AuthEmailHeaderName, _authEmail);
        httpClient.DefaultRequestHeaders.Add(AuthKeyHeaderName, _authKey);
    }
}
