using CloudflareAI.Models;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace CloudflareAI.Services;

/// <summary>
/// 提供由 Cloudflare Workers AI 驱动的文本生成功能。
/// </summary>
public interface IRunService
{
    /// <summary>
    /// 执行文本生成请求，并返回单次 JSON 响应或 SSE 流式响应帧。
    /// </summary>
    IAsyncEnumerable<CloudflareTextGenerationResult> TextGenerationAsync(
        string model,
        CloudflareTextGenerationRequest request,
        CancellationToken cancellationToken);
}

internal sealed class RunService : CloudflareApiServiceBase, IRunService
{
    // SSE 流结束标记
    private const string SseTerminationMarker = "[DONE]";
    // SSE 数据行前缀
    private const string SseDataPrefix = "data:";
    // SSE 注释行前缀
    private const string SseCommentPrefix = ":";
    // SSE 数据前缀长度
    private const int SseDataPrefixLength = 5;  // "data:".Length

    public RunService(CloudflareClient client)
        : base(client)
    {
    }

    public async IAsyncEnumerable<CloudflareTextGenerationResult> TextGenerationAsync(
        string model,
        CloudflareTextGenerationRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model);

        if (request.Stream == true)
        {
            await foreach (var item in StreamEventPostAsync(
                               $"/ai/run/{model}",
                               request,
                               cancellationToken).ConfigureAwait(false))
            {
                yield return item;
            }

            yield break;
        }

        var result = await PostAsync<CloudflareTextGenerationResult>(
            $"/ai/run/{model}",
            request,
            cancellationToken).ConfigureAwait(false);

        yield return result;
    }

    private async IAsyncEnumerable<CloudflareTextGenerationResult> StreamEventPostAsync(
        string relativePath,
        CloudflareTextGenerationRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var requestMessage = CreateJsonPostRequest(relativePath, request);

        requestMessage.Headers.Accept.Clear();
        requestMessage.Headers.Accept.ParseAdd("text/event-stream");

        using var responseMessage = await Client
            .SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        if (!responseMessage.IsSuccessStatusCode)
        {
            var responseBody = await responseMessage.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            throw CreateException(responseMessage.StatusCode, responseBody, DeserializeResponse<JsonElement>(responseBody)?.Errors);
        }

        await using var stream = await responseMessage.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using var reader = new StreamReader(stream);
        var dataBuffer = new StringBuilder();

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (line is null)
            {
                break;
            }

            if (line.Length == 0)
            {
                var data = FlushDataBuffer(dataBuffer);
                if (data is not null)
                {
                    yield return DeserializeSsePayload(data);
                }

                continue;
            }

            if (line.StartsWith(SseCommentPrefix))
            {
                continue;
            }

            if (line.StartsWith(SseDataPrefix, StringComparison.OrdinalIgnoreCase))
            {
                dataBuffer.AppendLine(line[SseDataPrefixLength..].Trim());
            }
        }

        var trailingData = FlushDataBuffer(dataBuffer);
        if (trailingData is not null)
        {
            yield return DeserializeSsePayload(trailingData);
        }
    }

    private static string? FlushDataBuffer(StringBuilder dataBuffer)
    {
        if (dataBuffer.Length == 0)
        {
            return null;
        }

        var payload = dataBuffer.ToString().Trim();
        dataBuffer.Clear();

        if (payload.Length == 0 || string.Equals(payload, SseTerminationMarker, StringComparison.Ordinal))
        {
            return null;
        }

        return payload;
    }

    private static CloudflareTextGenerationResult DeserializeSsePayload(string payload)
    {
        try
        {
            return JsonSerializer.Deserialize<CloudflareTextGenerationResult>(payload, SerializerOptions);
        }
        catch (JsonException ex)
        {
            var preview = payload.Length <= 200 ? payload : payload[..200];
            throw new JsonException($"无法解析 Cloudflare SSE 载荷片段：{preview}", ex);
        }
    }
}
