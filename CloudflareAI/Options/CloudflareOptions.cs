

namespace CloudflareAI.Options;

public sealed class CloudflareOptions
{
    public const string DefaultBaseUrl = "https://api.cloudflare.com/client/v4/";

    public ICloudflareAuthHandler? AuthHandler { get; private set; }
    public string AccountId { get; set; } = null!;
    public string BaseUrl { get; init; } = DefaultBaseUrl;

    public void UseTokenAuth(string apiToken)
    {
        AuthHandler=new TokenAuthCloudflareHandler(apiToken);
    }

    public void UseEmailAuth(string authEmail, string authKey)
    {
        AuthHandler = new EmailAuthCloudflareHandler(authEmail,authKey);
    }
}
