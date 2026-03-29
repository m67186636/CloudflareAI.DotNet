using System.Net;
using System.Text.Json.Serialization;

namespace CloudflareAI.Models;

/// <summary>
/// 表示标准的 Cloudflare API 响应封装。
/// </summary>
public record class CloudflareResponse<TResult>(
    [property: JsonPropertyName("success")] bool Success,
    [property: JsonPropertyName("errors")] IReadOnlyCollection<CloudflareError>? Errors,
    [property: JsonPropertyName("messages")] IReadOnlyCollection<string>? Messages,
    [property: JsonPropertyName("result")] TResult? Result);

/// <summary>
/// 描述 Cloudflare 返回的 API 错误。
/// </summary>
public record struct CloudflareError(
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("expected")] string? Expected,
    [property: JsonPropertyName("received")] string? Received,
    [property: JsonPropertyName("path")] string[]? Path,
    [property: JsonPropertyName("message")] string Message);

/// <summary>
/// 描述列表响应中包含的分页信息。
/// </summary>
public record struct CloudflarePagedInfo(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("page")] int Page,
    [property: JsonPropertyName("per_page")] int PerPage,
    [property: JsonPropertyName("total_count")] int TotalCount);

/// <summary>
/// 表示分页的 Cloudflare API 响应。
/// </summary>
public record class CloudflarePagedResponse<TResult>(
    [property: JsonPropertyName("success")] bool Success,
    [property: JsonPropertyName("errors")] IReadOnlyCollection<CloudflareError>? Errors,
    [property: JsonPropertyName("messages")] IReadOnlyCollection<string>? Messages,
    [property: JsonPropertyName("result")] IReadOnlyCollection<TResult> Result,
    [property: JsonPropertyName("result_info")] CloudflarePagedInfo ResultInfo);

/// <summary>
/// 提供对失败响应中包含的 Cloudflare API 错误的访问。
/// </summary>
public class CloudflareApiException : Exception
{
    public CloudflareApiException(
        HttpStatusCode statusCode,
        string responseBody,
        IReadOnlyCollection<CloudflareError> errors)
        : base(string.Join(Environment.NewLine, errors.Select(e => e.Message)))
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
        Errors = errors;
    }

    /// <summary>
    /// 获取服务器返回的 HTTP 状态码。
    /// </summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// 获取用于故障排除的原始响应正文。
    /// </summary>
    public string ResponseBody { get; }

    /// <summary>
    /// 获取解析后的 Cloudflare 错误列表。
    /// </summary>
    public IReadOnlyCollection<CloudflareError> Errors { get; }
}
