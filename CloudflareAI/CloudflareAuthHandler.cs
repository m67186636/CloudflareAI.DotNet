using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudflareAI;

public interface ICloudflareAuthHandler
{
    public void ApplyAuthentication(HttpClient httpClient);
}
internal sealed class TokenAuthCloudflareHandler : ICloudflareAuthHandler
{
    private readonly string _apiToken;
    public TokenAuthCloudflareHandler(string apiToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiToken);
        _apiToken = apiToken;
    }
    public void ApplyAuthentication(HttpClient httpClient)
    {
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiToken);
    }
}
internal sealed class EmailAuthCloudflareHandler : ICloudflareAuthHandler
{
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
        httpClient.DefaultRequestHeaders.Add("X-Auth-Email", _authEmail);
        httpClient.DefaultRequestHeaders.Add("X-Auth-Key", _authKey);
    }
}