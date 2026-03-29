using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CloudflareAI.Models;


public record class CloudflareResponse<TResult>(
    [property: JsonPropertyName("success")] bool Success,
    [property: JsonPropertyName("errors")] List<CloudflareError>? Errors,
    [property: JsonPropertyName("messages")] List<string>? Messages,
    [property: JsonPropertyName("result")] TResult Result
    );

public record struct CloudflareError(
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("expected")] string Expected,
    [property: JsonPropertyName("received")] string Received,
    [property: JsonPropertyName("path")] string[]? Path,
    [property: JsonPropertyName("message")] string Message);


public record struct CloudflarePagedInfo(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("page")] int Page,
    [property: JsonPropertyName("per_page")] int PerPage,
    [property: JsonPropertyName("total_count")] int TotalCount
    );
public record class CloudflarePagedResponse<TResult>(
    bool Success,
    List<CloudflareError>? Errors,
    List<string>? Messages,
    List<TResult> Result,
    [property: JsonPropertyName("result_info")] CloudflarePagedInfo ResultInfo
    ): CloudflareResponse<List<TResult>>(Success, Errors, Messages, Result);


public class CloudflareErrorException : Exception
{
    public IReadOnlyCollection<CloudflareError> Errors { get; }
    public CloudflareErrorException(IEnumerable<CloudflareError> errors)
        : base(string.Join('\n', errors.Select(e => e.Message)))
    {
        Errors = errors.ToList().AsReadOnly();
    }
    public CloudflareErrorException(CloudflareError error)
        : base(error.Message)
    {
        Errors = [error];
    }
}