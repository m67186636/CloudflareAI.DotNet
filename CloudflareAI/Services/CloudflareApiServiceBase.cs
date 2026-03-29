using CloudflareAI.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace CloudflareAI.Services;

internal abstract class CloudflareApiServiceBase
{
    // 查询字符串前缀
    private const char QueryStringPrefix = '?';
    // 查询字符串分隔符
    private const char QueryStringSeparator = '&';
    // 查询字符串键值分隔符
    private const char QueryStringEquals = '=';

    protected static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    protected CloudflareClient Client { get; }

    protected CloudflareApiServiceBase(CloudflareClient client)
    {
        Client = client ?? throw new ArgumentNullException(nameof(client));
    }

    protected async ValueTask<T> PostAsync<T>(string relativePath, object request, CancellationToken cancellationToken)
    {
        using var requestMessage = CreateJsonPostRequest(relativePath, request);

        using var responseMessage = await Client
            .SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        return await ReadResponseAsync<T>(responseMessage, cancellationToken).ConfigureAwait(false);
    }

    protected async ValueTask<T> GetAsync<T>(string relativePath, CancellationToken cancellationToken, object? request = null)
    {
        var url = Client.GetPath(relativePath);
        if (request is not null)
        {
            url += ToQueryString(request);
        }

        using var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
        using var responseMessage = await Client
            .SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        return await ReadResponseAsync<T>(responseMessage, cancellationToken).ConfigureAwait(false);
    }

    protected static async ValueTask<T> ReadResponseAsync<T>(HttpResponseMessage responseMessage, CancellationToken cancellationToken)
    {
        var body = await responseMessage.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var response = DeserializeResponse<T>(body);

        if (!responseMessage.IsSuccessStatusCode)
        {
            throw CreateException(responseMessage.StatusCode, body, response?.Errors);
        }

        if (response is null)
        {
            throw new JsonException("Failed to deserialize the Cloudflare response body.");
        }

        if (!response.Success)
        {
            throw CreateException(responseMessage.StatusCode, body, response.Errors);
        }

        if (response.Result is null)
        {
            throw new InvalidOperationException("Cloudflare API 返回成功状态但结果为空。");
        }

        return response.Result;
    }

    protected HttpRequestMessage CreateJsonPostRequest(string relativePath, object request)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        ArgumentNullException.ThrowIfNull(request);

        return new HttpRequestMessage(HttpMethod.Post, Client.GetPath(relativePath))
        {
            Content = JsonContent.Create(request, options: SerializerOptions)
        };
    }

    protected static CloudflareResponse<T>? DeserializeResponse<T>(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        return JsonSerializer.Deserialize<CloudflareResponse<T>>(body, SerializerOptions);
    }

    protected static CloudflareApiException CreateException(
        HttpStatusCode statusCode,
        string responseBody,
        IReadOnlyCollection<CloudflareError>? errors)
    {
        if (errors is { Count: > 0 })
        {
            return new CloudflareApiException(statusCode, responseBody, errors);
        }

        return new CloudflareApiException(
            statusCode,
            responseBody,
            [new CloudflareError(0, null, null, null, $"Cloudflare API request failed with status code {(int)statusCode}.")]);
    }

    public static string ToQueryString(object value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var node = JsonSerializer.SerializeToNode(value, SerializerOptions);
        if (node is not JsonObject obj || obj.Count == 0)
        {
            return string.Empty;
        }

        var list = new List<string>();
        foreach (var kv in obj)
        {
            if (kv.Value is null)
            {
                continue;
            }

            list.Add($"{Uri.EscapeDataString(kv.Key)}{QueryStringEquals}{Uri.EscapeDataString(kv.Value.ToString())}");
        }

        return list.Count == 0 ? string.Empty : $"{QueryStringPrefix}{string.Join(QueryStringSeparator, list)}";
    }
}
