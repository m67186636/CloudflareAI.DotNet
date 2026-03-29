namespace CloudflareAI.Options;

/// <summary>
/// 表示调用 Cloudflare AI API 所需的设置。
/// </summary>
public sealed class CloudflareOptions
{
    public const string DefaultBaseUrl = "https://api.cloudflare.com/client/v4/";

    /// <summary>
    /// 获取客户端使用的身份验证策略。
    /// </summary>
    public ICloudflareAuthHandler? AuthHandler { get; private set; }

    /// <summary>
    /// 获取或设置 Cloudflare 账户标识符。
    /// </summary>
    public string AccountId { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置基础 API 地址。
    /// </summary>
    public string BaseUrl { get; init; } = DefaultBaseUrl;

    /// <summary>
    /// 配置 Bearer Token 身份验证。
    /// </summary>
    public void UseTokenAuth(string apiToken)
    {
        AuthHandler = new TokenAuthCloudflareHandler(apiToken);
    }

    /// <summary>
    /// 配置邮箱与 API 密钥身份验证。
    /// </summary>
    public void UseEmailAuth(string authEmail, string authKey)
    {
        AuthHandler = new EmailAuthCloudflareHandler(authEmail, authKey);
    }

    internal void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(AccountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(BaseUrl);

        if (AuthHandler is null)
        {
            throw new InvalidOperationException("Cloudflare 身份验证信息未配置。");
        }
    }
}
